using System;
using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Manages the single draggable anchor icon (Single mode)
    /// </summary>
    public class AnchorIconManager
    {
        private readonly Chart _chart;
        private readonly Bars _bars;
        private readonly int _tag;
        private readonly Func<Color> _colorGetter;
        private readonly Func<int, double> _snapPrice;

        private ChartIcon _icon;
        private int _lastBarIndex = -1;
        private double _lastPrice = double.NaN;
        private int _suppressPollCycles = 0;

        private static readonly Dictionary<string, DateTime> _persistedTimes = new Dictionary<string, DateTime>();

        public event Action<int> AnchorChanged;

        public AnchorIconManager(Chart chart, Bars bars, int tag, Func<Color> colorGetter, Func<int, double> snapPrice)
        {
            _chart = chart ?? throw new ArgumentNullException(nameof(chart));
            _bars = bars ?? throw new ArgumentNullException(nameof(bars));
            _tag = tag;
            _colorGetter = colorGetter ?? throw new ArgumentNullException(nameof(colorGetter));
            _snapPrice = snapPrice ?? throw new ArgumentNullException(nameof(snapPrice));

            _chart.ObjectsRemoved += OnObjectsRemoved;
        }

        public static string IconName(int tag) => "VwapAnchor_" + tag;

        private string PersistKey => _bars.SymbolName + "_" + _tag;

        /// <summary>
        /// Removes every anchor icon (Single and Dual) of an instance
        /// </summary>
        public static void RemoveAll(Chart chart, int tag)
        {
            chart.RemoveObject(IconName(tag));
            chart.RemoveObject(DualAnchorIconManager.StartName(tag));
            chart.RemoveObject(DualAnchorIconManager.EndName(tag));
        }

        /// <summary>
        /// Initialize or restore the icon. Restore priority: icon already on the chart,
        /// then the Dual start icon (carried over), then persisted time, then default offset.
        /// </summary>
        public int Initialize(int defaultBarOffset)
        {
            int last = _bars.Count - 1;

            // Carry over the Dual start icon as the single anchor
            int carried = -1;
            var dualStart = _chart.FindObject(DualAnchorIconManager.StartName(_tag)) as ChartIcon;
            if (dualStart != null)
                carried = FindClosestBarIndex(dualStart.Time);
            _chart.RemoveObject(DualAnchorIconManager.StartName(_tag));
            _chart.RemoveObject(DualAnchorIconManager.EndName(_tag));

            int index;
            var existing = _chart.FindObject(IconName(_tag)) as ChartIcon;
            if (existing != null)
            {
                index = FindClosestBarIndex(existing.Time);
            }
            else if (carried >= 0)
            {
                index = carried;
            }
            else
            {
                index = Math.Max(0, last - defaultBarOffset);
                DateTime saved;
                if (_persistedTimes.TryGetValue(PersistKey, out saved))
                    index = FindClosestBarIndex(saved);
            }

            index = Math.Max(0, Math.Min(index, last));

            _icon = DrawIcon(index);
            _lastBarIndex = index;
            _lastPrice = _snapPrice(index);
            _persistedTimes[PersistKey] = _bars.OpenTimes[index];
            return index;
        }

        /// <summary>
        /// Check if the icon moved to another bar. Fires AnchorChanged only when the bar index changed.
        /// </summary>
        public bool CheckPositionChanged()
        {
            if (_suppressPollCycles > 0) { _suppressPollCycles--; return false; }
            if (_icon == null) return false;

            int barIndex = FindClosestBarIndex(_icon.Time);
            if (barIndex < 0 || barIndex >= _bars.Count)
                return false;

            if (barIndex == _lastBarIndex && _icon.Y == _lastPrice)
                return false;

            double snapped = _snapPrice(barIndex);
            if (_icon.Y != snapped) { _icon.Y = snapped; _suppressPollCycles = 2; }

            bool barChanged = barIndex != _lastBarIndex;

            _persistedTimes[PersistKey] = _bars.OpenTimes[barIndex];
            _lastBarIndex = barIndex;
            _lastPrice = snapped;

            if (!barChanged)
                return false;

            AnchorChanged?.Invoke(barIndex);
            return true;
        }

        public void RefreshColor()
        {
            if (_icon != null)
                _icon.Color = _colorGetter();
        }

        public void Detach()
        {
            _chart.ObjectsRemoved -= OnObjectsRemoved;
        }

        private ChartIcon DrawIcon(int barIndex)
        {
            var icon = _chart.DrawIcon(IconName(_tag), ChartIconType.Circle,
                _bars.OpenTimes[barIndex], _snapPrice(barIndex), _colorGetter());
            icon.IsInteractive = true;
            icon.Comment = "VWAP Instance ID: " + _tag;
            return icon;
        }

        private void OnObjectsRemoved(ChartObjectsRemovedEventArgs args)
        {
            foreach (var obj in args.ChartObjects)
            {
                if (obj.Name == IconName(_tag) && _lastBarIndex >= 0)
                {
                    _icon = DrawIcon(_lastBarIndex);
                    _lastPrice = _snapPrice(_lastBarIndex);
                    break;
                }
            }
        }

        private int FindClosestBarIndex(DateTime targetTime)
        {
            int count = _bars.Count;
            if (count == 0) return -1;

            int idx = _bars.OpenTimes.GetIndexByTime(targetTime);
            if (idx < 0) return 0;
            if (_bars.OpenTimes[idx] == targetTime) return idx;

            // Forward bias on tie
            int next = idx + 1;
            if (next >= count) return idx;

            long distBefore = (targetTime - _bars.OpenTimes[idx]).Ticks;
            long distAfter = (_bars.OpenTimes[next] - targetTime).Ticks;
            return distAfter <= distBefore ? next : idx;
        }
    }
}