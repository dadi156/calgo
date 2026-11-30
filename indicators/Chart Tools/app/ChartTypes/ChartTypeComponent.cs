using cAlgo.API;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.ChartTypes
{
    public sealed class ChartTypeComponent : IComponent
    {
        private readonly Chart _chart;

        public ChartTypeComponent(IndicatorHost host, ChartTypeState state)
        {
            _chart = host.Chart;
            State = state;
        }

        public ChartTypeState State { get; }

        public ChartType Current => _chart.ChartType;

        public void Initialize()
        {
        }

        public void Calculate(int index)
        {
        }

        public void Dispose()
        {
        }

        public void SetChartType(ChartType chartType)
        {
            _chart.ChartType = chartType;
        }
    }
}