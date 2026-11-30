using System;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.BidAsk
{
    public sealed class BidAskComponent : IComponent
    {
        private const string AskLineName = "DS_BidAsk_Ask";
        private const string BidLineName = "DS_BidAsk_Bid";

        private readonly IndicatorHost _host;
        private readonly BidAskState _state;

        public BidAskComponent(IndicatorHost host, BidAskState state)
        {
            _host = host;
            _state = state;
        }

        // The platform's own price lines are hidden while these lines are enabled
        public void Initialize()
        {
            bool platformLines = !_state.IsEnabled;
            _host.Chart.DisplaySettings.BidPriceLine = platformLines;
            _host.Chart.DisplaySettings.AskPriceLine = platformLines;
        }

        public void Calculate(int index)
        {
            // Only process the last available bar
            if (!_state.IsEnabled || index != _host.Bars.ClosePrices.Count - 1)
                return;

            try
            {
                DateTime time1 = _host.Bars.OpenTimes[index];
                DateTime time2 = time1.AddMilliseconds(1);

                var askLine = _host.Chart.DrawTrendLine(AskLineName, time1, _host.Symbol.Ask, time2, _host.Symbol.Ask, _state.AskColor);
                askLine.ExtendToInfinity = true;
                askLine.Thickness = 1;

                var bidLine = _host.Chart.DrawTrendLine(BidLineName, time1, _host.Symbol.Bid, time2, _host.Symbol.Bid, _state.BidColor);
                bidLine.ExtendToInfinity = true;
                bidLine.Thickness = 1;
            }
            catch (Exception)
            {
                // Silently handle exceptions
            }
        }

        public void Dispose()
        {
            if (_state.IsEnabled)
            {
                _host.Chart.DisplaySettings.BidPriceLine = true;
                _host.Chart.DisplaySettings.AskPriceLine = true;
            }
        }
    }
}