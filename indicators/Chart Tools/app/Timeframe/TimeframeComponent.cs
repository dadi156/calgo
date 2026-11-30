using System;
using cAlgo.API;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.Timeframe
{
    public sealed class TimeframeComponent : IComponent
    {
        private readonly Chart _chart;
        private TimeFrame _lastTimeFrame;

        public TimeframeComponent(IndicatorHost host, TimeframeCatalog catalog)
        {
            _chart = host.Chart;
            Catalog = catalog;
        }

        public TimeframeCatalog Catalog { get; }

        // Raised when the chart timeframe changed (the buttons refresh their active state)
        public event Action TimeFrameChanged;

        public void Initialize()
        {
            _lastTimeFrame = _chart.TimeFrame;
        }

        public void Calculate(int index)
        {
            if (_chart.TimeFrame == _lastTimeFrame)
                return;

            _lastTimeFrame = _chart.TimeFrame;
            TimeFrameChanged?.Invoke();
        }

        public void Dispose()
        {
        }

        public void Change(TimeFrame timeframe)
        {
            _chart.TryChangeTimeFrame(timeframe);
        }
    }
}