using System;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.Spread
{
    // Raises the current spread in pips on every bar update; the UI shows it.
    public sealed class SpreadComponent : IComponent
    {
        private readonly IndicatorHost _host;
        private readonly bool _enabled;

        public SpreadComponent(IndicatorHost host, bool enabled)
        {
            _host = host;
            _enabled = enabled;
        }

        public event Action<double> SpreadUpdated;

        public void Initialize()
        {
        }

        public void Calculate(int index)
        {
            if (!_enabled)
                return;

            SpreadUpdated?.Invoke(_host.Symbol.Spread / _host.Symbol.PipSize);
        }

        public void Dispose()
        {
        }
    }
}