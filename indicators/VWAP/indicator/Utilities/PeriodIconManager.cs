using System;
using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Manages the static circle icons drawn at the start of each period
    /// (all reset periods except AnchorPoint, which uses the draggable anchor icons)
    /// </summary>
    public class PeriodIconManager
    {
        private const int MAX_ICONS = 100;

        private class Entry
        {
            public DateTime Time;
            public double Price;
            public bool Drawn;
        }

        private readonly Chart _chart;
        private readonly Bars _bars;
        private readonly int _tag;
        private readonly Func<Color> _colorGetter;
        private readonly Func<int, double> _snapPrice;

        private readonly List<Entry> _entries = new List<Entry>();
        private bool _hasPending;
        private Color _lastColor;

        public PeriodIconManager(Chart chart, Bars bars, int tag, Func<Color> colorGetter, Func<int, double> snapPrice)
        {
            _chart = chart ?? throw new ArgumentNullException(nameof(chart));
            _bars = bars ?? throw new ArgumentNullException(nameof(bars));
            _tag = tag;
            _colorGetter = colorGetter ?? throw new ArgumentNullException(nameof(colorGetter));
            _snapPrice = snapPrice ?? throw new ArgumentNullException(nameof(snapPrice));
        }

        private static string NamePrefix(int tag) => "VwapPeriod_" + tag + "_";

        private string IconName(DateTime time) => NamePrefix(_tag) + time.Ticks;

        /// <summary>
        /// Removes every period icon of an instance (e.g. left over from a previous initialization)
        /// </summary>
        public static void RemoveAll(Chart chart, int tag)
        {
            string prefix = NamePrefix(tag);
            var names = new List<string>();

            foreach (ChartObject obj in chart.Objects)
            {
                if (obj.Name != null && obj.Name.StartsWith(prefix, StringComparison.Ordinal))
                    names.Add(obj.Name);
            }

            foreach (string name in names)
                chart.RemoveObject(name);
        }

        /// <summary>
        /// Register the first bar of a period. The icon is drawn on the next Draw call.
        /// Only the most recent MAX_ICONS periods are kept.
        /// </summary>
        public void Add(int barIndex)
        {
            _entries.Add(new Entry
            {
                Time = _bars.OpenTimes[barIndex],
                Price = _snapPrice(barIndex)
            });
            _hasPending = true;

            while (_entries.Count > MAX_ICONS)
                RemoveEntry(0);
        }

        /// <summary>
        /// Remove the icons of periods that start before the given time
        /// </summary>
        public void RemoveBefore(DateTime time)
        {
            while (_entries.Count > 0 && _entries[0].Time < time)
                RemoveEntry(0);
        }

        /// <summary>
        /// Draw the icons registered since the last call
        /// </summary>
        public void Draw()
        {
            if (!_hasPending)
                return;

            _lastColor = _colorGetter();

            foreach (Entry entry in _entries)
            {
                if (entry.Drawn)
                    continue;

                ChartIcon icon = _chart.DrawIcon(IconName(entry.Time), ChartIconType.Circle,
                    entry.Time, entry.Price, _lastColor);
                icon.IsInteractive = false;
                entry.Drawn = true;
            }

            _hasPending = false;
        }

        /// <summary>
        /// Remove all icons and forget all periods
        /// </summary>
        public void Clear()
        {
            while (_entries.Count > 0)
                RemoveEntry(0);

            _hasPending = false;
        }

        public void RefreshColor()
        {
            Color color = _colorGetter();
            if (color.Equals(_lastColor))
                return;

            _lastColor = color;

            foreach (Entry entry in _entries)
            {
                if (!entry.Drawn)
                    continue;

                var icon = _chart.FindObject(IconName(entry.Time)) as ChartIcon;
                if (icon != null)
                    icon.Color = color;
            }
        }

        private void RemoveEntry(int index)
        {
            Entry entry = _entries[index];
            if (entry.Drawn)
                _chart.RemoveObject(IconName(entry.Time));

            _entries.RemoveAt(index);
        }
    }
}