using System;
using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Manages the start/end anchor icons used in Dual mode.
    /// AnchorsChanged always reports (lowerIndex, higherIndex).
    /// </summary>
    public class DualAnchorIconManager
    {
        private readonly Chart _chart;
        private readonly Bars _bars;
        private readonly int _tag;
        private readonly Func<Color> _colorGetter;
        private readonly Func<int, double> _snapPrice;

        private ChartIcon _startIcon;
        private ChartIcon _endIcon;
        private int _lastStartBar = -1;
        private int _lastEndBar = -1;
        private double _lastStartPrice = double.NaN;
        private double _lastEndPrice = double.NaN;
        private int _suppressPollCycles = 0;

        private static readonly Dictionary<string, DateTime> _persistedStartTimes = new Dictionary<string, DateTime>();
        private static readonly Dictionary<string, DateTime> _persistedEndTimes = new Dictionary<string, DateTime>();

        public event Action<int, int> AnchorsChanged;

        public DualAnchorIconManager(Chart chart, Bars bars, int tag, Func<Color> colorGetter, Func<int, double> snapPrice)
        {
            _chart = chart ?? throw new ArgumentNullException(nameof(chart));
            _bars = bars ?? throw new ArgumentNullException(nameof(bars));
            _tag = tag;
            _colorGetter = colorGetter ?? throw new ArgumentNullException(nameof(colorGetter));
            _snapPrice = snapPrice ?? throw new ArgumentNullException(nameof(snapPrice));

            _chart.ObjectsRemoved += OnObjectsRemoved;
        }

        public static string StartName(int tag) => "VwapAnchorStart_" + tag;
        public static string EndName(int tag) => "VwapAnchorEnd_" + tag;

        private string PersistKey => _bars.SymbolName + "_" + _tag;

        /// <summary>
        /// Initialize or restore both icons. Restore priority: icons already on the chart,
        /// then (start only) the Single-mode icon, then persisted times, then defaults
        /// (start = defaultStartTime or last bar - offset, end = last bar).
        /// </summary>
        public (int startIndex, int endIndex) Initialize(int defaultBarOffset, DateTime? defaultStartTime = null)
        {
            int last = _bars.Count - 1;
            int startBar;
            int endBar;

            var existingStart = _chart.FindObject(StartName(_tag)) as ChartIcon;
            var existingEnd = _chart.FindObject(EndName(_tag)) as ChartIcon;

            if (existingStart != null && existingEnd != null)
            {
                startBar = FindClosestBarIndex(existingStart.Time);
                endBar = FindClosestBarIndex(existingEnd.Time);
            }
            else
            {
                startBar = defaultStartTime.HasValue
                    ? FindClosestBarIndex(defaultStartTime.Value)
                    : Math.Max(0, last - defaultBarOffset);
                endBar = last;

                DateTime saved;
                if (_persistedStartTimes.TryGetValue(PersistKey, out saved))
                    startBar = FindClosestBarIndex(saved);
                if (_persistedEndTimes.TryGetValue(PersistKey, out saved))
                    endBar = FindClosestBarIndex(saved);

                // Carry over the Single-mode icon as the start anchor
                var single = _chart.FindObject(AnchorIconManager.IconName(_tag)) as ChartIcon;
                if (single != null)
                {
                    startBar = FindClosestBarIndex(single.Time);
                    _chart.RemoveObject(AnchorIconManager.IconName(_tag));
                    if (endBar <= startBar)
                        endBar = last;
                }
            }

            startBar = Math.Max(0, Math.Min(startBar, last));
            endBar = Math.Max(0, Math.Min(endBar, last));

            if (startBar > endBar)
            {
                int t = startBar;
                startBar = endBar;
                endBar = t;
            }
            if (startBar == endBar)
            {
                if (endBar < last) endBar++;
                else startBar = Math.Max(0, startBar - 1);
            }

            _startIcon = DrawIcon(StartName(_tag), startBar);
            _endIcon = DrawIcon(EndName(_tag), endBar);

            _lastStartBar = startBar;
            _lastEndBar = endBar;
            _lastStartPrice = _snapPrice(startBar);
            _lastEndPrice = _snapPrice(endBar);
            _persistedStartTimes[PersistKey] = _bars.OpenTimes[startBar];
            _persistedEndTimes[PersistKey] = _bars.OpenTimes[endBar];

            return (startBar, endBar);
        }

        /// <summary>
        /// Check if either icon has moved. Fires AnchorsChanged only when a bar index changed.
        /// </summary>
        public bool CheckPositionChanged()
        {
            if (_suppressPollCycles > 0) { _suppressPollCycles--; return false; }
            if (_startIcon == null || _endIcon == null) return false;

            int si = FindClosestBarIndex(_startIcon.Time);
            int ei = FindClosestBarIndex(_endIcon.Time);
            if (si < 0 || si >= _bars.Count || ei < 0 || ei >= _bars.Count)
                return false;

            if (si == _lastStartBar && ei == _lastEndBar
                && _startIcon.Y == _lastStartPrice && _endIcon.Y == _lastEndPrice)
                return false;

            double startSnapped = _snapPrice(si);
            double endSnapped = _snapPrice(ei);
            if (_startIcon.Y != startSnapped) { _startIcon.Y = startSnapped; _suppressPollCycles = 2; }
            if (_endIcon.Y != endSnapped) { _endIcon.Y = endSnapped; _suppressPollCycles = 2; }

            bool barsChanged = si != _lastStartBar || ei != _lastEndBar;

            _lastStartBar = si;
            _lastEndBar = ei;
            _lastStartPrice = startSnapped;
            _lastEndPrice = endSnapped;
            _persistedStartTimes[PersistKey] = _bars.OpenTimes[si];
            _persistedEndTimes[PersistKey] = _bars.OpenTimes[ei];

            // Both icons on the same bar: keep the last valid range
            if (!barsChanged || si == ei)
                return false;

            AnchorsChanged?.Invoke(Math.Min(si, ei), Math.Max(si, ei));
            return true;
        }

        public void RefreshColor()
        {
            if (_startIcon != null) _startIcon.Color = _colorGetter();
            if (_endIcon != null) _endIcon.Color = _colorGetter();
        }

        public void Detach()
        {
            _chart.ObjectsRemoved -= OnObjectsRemoved;
        }

        private ChartIcon DrawIcon(string name, int barIndex)
        {
            var icon = _chart.DrawIcon(name, ChartIconType.Circle, _bars.OpenTimes[barIndex], _snapPrice(barIndex), _colorGetter());
            icon.IsInteractive = true;
            icon.Comment = "VWAP Instance ID: " + _tag;
            return icon;
        }

        private void OnObjectsRemoved(ChartObjectsRemovedEventArgs args)
        {
            foreach (var obj in args.ChartObjects)
            {
                if (obj.Name == StartName(_tag) && _lastStartBar >= 0)
                    _startIcon = DrawIcon(StartName(_tag), _lastStartBar);
                else if (obj.Name == EndName(_tag) && _lastEndBar >= 0)
                    _endIcon = DrawIcon(EndName(_tag), _lastEndBar);
            }
        }

        private int FindClosestBarIndex(DateTime targetTime)
        {
            int count = _bars.Count;
            if (count == 0) return -1;

            int idx = _bars.OpenTimes.GetIndexByTime(targetTime);
            if (idx < 0) return 0;
            if (_bars.OpenTimes[idx] == targetTime) return idx;

            int next = idx + 1;
            if (next >= count) return idx;

            long distBefore = (targetTime - _bars.OpenTimes[idx]).Ticks;
            long distAfter = (_bars.OpenTimes[next] - targetTime).Ticks;
            return distAfter <= distBefore ? next : idx;
        }
    }
}