using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.RoundNumbers
{
    public sealed class RoundNumbersComponent : IComponent
    {
        private const int MaxRoundLevels = 100;

        private readonly IndicatorHost _host;
        private readonly RoundNumbersRenderer _renderer;
        private readonly Chart _chart;
        private readonly Bars _bars;
        private readonly Symbol _symbol;
        private readonly int _multiplier;
        private readonly Color _color;
        private readonly LineStyle _lineStyle;
        private readonly string _fontFamily;
        private readonly int _fontSize;
        private readonly bool _isEnabled;

        private double _lastFirstLevel = double.NaN;
        private double _lastLastLevel = double.NaN;
        private DateTime _lastBarTime = DateTime.MinValue;

        public RoundNumbersComponent(IndicatorHost host, RoundNumbersRenderer renderer,
            bool isEnabled, int multiplier, Color color, LineStyle lineStyle, string fontFamily, int fontSize)
        {
            _host = host;
            _renderer = renderer;
            _chart = host.Chart;
            _bars = host.Bars;
            _symbol = host.Symbol;
            _isEnabled = isEnabled;
            _multiplier = multiplier;
            _color = color;
            _lineStyle = lineStyle;
            _fontFamily = fontFamily;
            _fontSize = fontSize;
        }

        // ─── IComponent ───────────────────────────────────────────────────────

        public void Initialize()
        {
            _chart.ZoomChanged += OnChartZoomChanged;
            _chart.ScrollChanged += OnChartScrollChanged;
        }

        public void Calculate(int index)
        {
            if (_host.IsLastBar)
                Update();
        }

        public void Dispose()
        {
            _chart.ZoomChanged -= OnChartZoomChanged;
            _chart.ScrollChanged -= OnChartScrollChanged;
            RemoveAll();
        }

        private void OnChartZoomChanged(ChartZoomEventArgs args) => Update();

        private void OnChartScrollChanged(ChartScrollEventArgs args) => Update();

        public void Update()
        {
            if (!_isEnabled)
                return;

            if (_chart.FirstVisibleBarIndex < 0 || _chart.LastVisibleBarIndex < 0)
                return;

            int startIndex = Math.Max(0, _chart.FirstVisibleBarIndex);
            int endIndex = Math.Min(_bars.Count - 1, _chart.LastVisibleBarIndex);

            if (startIndex > endIndex)
                return;

            double highestVisible = double.MinValue;
            double lowestVisible = double.MaxValue;

            for (int i = startIndex; i <= endIndex; i++)
            {
                if (_bars.HighPrices[i] > highestVisible)
                    highestVisible = _bars.HighPrices[i];
                if (_bars.LowPrices[i] < lowestVisible)
                    lowestVisible = _bars.LowPrices[i];
            }

            double lowestPips = lowestVisible / _symbol.PipSize;
            double highestPips = highestVisible / _symbol.PipSize;

            double firstLevel = Math.Floor(lowestPips / _multiplier) * _multiplier;
            double lastLevel = Math.Ceiling(highestPips / _multiplier) * _multiplier;

            if ((lastLevel - firstLevel) / _multiplier > MaxRoundLevels)
                return;

            DateTime endTime = _bars.OpenTimes[_bars.Count - 1];

            if (firstLevel == _lastFirstLevel && lastLevel == _lastLastLevel && endTime == _lastBarTime)
                return;

            _renderer.RemoveAll();

            _lastFirstLevel = firstLevel;
            _lastLastLevel = lastLevel;
            _lastBarTime = endTime;

            // Smallest positive gap among recent bars = real bar duration (gaps such as weekends only enlarge it)
            TimeSpan barDuration = TimeSpan.Zero;
            for (int i = Math.Max(1, _bars.Count - 20); i < _bars.Count; i++)
            {
                TimeSpan d = _bars.OpenTimes[i] - _bars.OpenTimes[i - 1];
                if (d > TimeSpan.Zero && (barDuration == TimeSpan.Zero || d < barDuration))
                    barDuration = d;
            }

            if (barDuration == TimeSpan.Zero)
                barDuration = TimeSpan.FromMinutes(1);

            DateTime extendedEndTime = endTime + TimeSpan.FromTicks(barDuration.Ticks * 10);

            for (double level = firstLevel; level <= lastLevel; level += _multiplier)
            {
                double price = level * _symbol.PipSize;
                _renderer.DrawRoundLevel(level, price, extendedEndTime, _color, _lineStyle, _fontFamily, _fontSize);
            }
        }

        public void RemoveAll()
        {
            _lastFirstLevel = double.NaN;
            _lastLastLevel = double.NaN;
            _lastBarTime = DateTime.MinValue;
            _renderer.RemoveAll();
        }
    }
}