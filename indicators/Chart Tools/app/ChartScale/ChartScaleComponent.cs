using cAlgo.API;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.ChartScale
{
    public sealed class ChartScaleComponent : IComponent
    {
        private readonly IndicatorHost _host;
        private readonly IndicatorDataSeries _topLine;
        private readonly IndicatorDataSeries _bottomLine;

        public ChartScaleComponent(IndicatorHost host, ChartScaleState state,
            IndicatorDataSeries topLine, IndicatorDataSeries bottomLine)
        {
            _host = host;
            State = state;
            _topLine = topLine;
            _bottomLine = bottomLine;
        }

        public ChartScaleState State { get; }

        public void Initialize()
        {
            // Nothing to set up: Calculate fills the output series.
        }

        public void Calculate(int index)
        {
            SetScaleAt(index);
        }

        public void Dispose()
        {
            // Output series are owned by the indicator.
        }

        // Same pip distance above and below; redraws every bar
        public void SetScale(int pips)
        {
            State.Top = pips;
            State.Bottom = pips;

            for (int i = 0; i < _host.Bars.Count; i++)
                SetScaleAt(i);
        }

        private void SetScaleAt(int i)
        {
            if (State.Top == 0 && State.Bottom == 0)
            {
                _topLine[i] = double.NaN;
                _bottomLine[i] = double.NaN;
                return;
            }

            _topLine[i] = _host.Bars.HighPrices[i] + State.Top * _host.Symbol.PipSize;
            _bottomLine[i] = _host.Bars.LowPrices[i] - State.Bottom * _host.Symbol.PipSize;
        }
    }
}