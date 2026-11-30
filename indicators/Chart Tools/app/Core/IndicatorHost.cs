using System;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Ct.Core
{
    // Wraps the Indicator members the components need.
    // Instance-only members are forwarded through delegates from the indicator class.
    public sealed class IndicatorHost
    {
        private readonly Func<bool> _isLastBar;

        public IndicatorHost(
            Bars bars,
            Chart chart,
            MarketData marketData,
            Symbol symbol,
            int instanceId,
            Func<bool> isLastBar)
        {
            Bars = bars;
            Chart = chart;
            MarketData = marketData;
            Symbol = symbol;
            InstanceId = instanceId;
            _isLastBar = isLastBar;
        }

        public Bars Bars { get; }
        public Chart Chart { get; }
        public MarketData MarketData { get; }
        public Symbol Symbol { get; }
        public int InstanceId { get; }

        public bool IsLastBar => _isLastBar();
    }
}