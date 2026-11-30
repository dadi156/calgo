using System;
using cAlgo.API;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.Zoom
{
    public sealed class ZoomComponent : IComponent
    {
        private readonly Chart _chart;

        // Event to notify when zoom level changes
        public event Action<int> ZoomLevelChanged;

        public ZoomComponent(IndicatorHost host, ZoomState state)
        {
            _chart = host.Chart;
            State = state;

            // Initialize the state with the current zoom level
            State.CurrentZoomLevel = _chart.ZoomLevel;
        }

        public ZoomState State { get; }

        public void Initialize()
        {
            _chart.ZoomChanged += OnChartZoomChanged;
        }

        public void Calculate(int index)
        {
        }

        public void Dispose()
        {
            _chart.ZoomChanged -= OnChartZoomChanged;
        }

        public void ZoomIn()
        {
            int newZoomLevel = State.CurrentZoomLevel + State.ZoomStep;

            // Ensure we don't exceed the maximum zoom level
            if (newZoomLevel <= State.MaxZoomLevel)
                SetZoomLevel(newZoomLevel);
        }

        public void ZoomOut()
        {
            int newZoomLevel = State.CurrentZoomLevel - State.ZoomStep;

            // Ensure we don't go below the minimum zoom level
            if (newZoomLevel >= State.MinZoomLevel)
                SetZoomLevel(newZoomLevel);
        }

        public void SetZoomLevelFromPreset(int level)
        {
            SetZoomLevel(level);
        }

        public void SetZoomLevel(int zoomLevel)
        {
            // Clamp to valid range, then round to the nearest multiple of 5
            zoomLevel = NormalizeZoomLevel(zoomLevel, State.MinZoomLevel, State.MaxZoomLevel);

            // Update the chart and state
            _chart.ZoomLevel = zoomLevel;
            State.CurrentZoomLevel = zoomLevel;

            // Notify subscribers
            ZoomLevelChanged?.Invoke(zoomLevel);
        }

        // Clamp to [min, max] then round to the nearest multiple of 5 (cTrader's zoom step)
        public static int NormalizeZoomLevel(int zoomLevel, int min, int max)
        {
            zoomLevel = Math.Max(min, Math.Min(max, zoomLevel));
            int remainder = zoomLevel % 5;
            zoomLevel = remainder < 3 ? zoomLevel - remainder : zoomLevel + (5 - remainder);
            return Math.Max(min, Math.Min(max, zoomLevel));
        }

        // Handle external zoom changes from cTrader
        private void OnChartZoomChanged(ChartZoomEventArgs args)
        {
            int newZoomLevel = _chart.ZoomLevel;

            // Only update if it's actually different
            if (State.CurrentZoomLevel != newZoomLevel)
            {
                // Update the state without changing the chart
                State.CurrentZoomLevel = newZoomLevel;

                // Notify subscribers
                ZoomLevelChanged?.Invoke(newZoomLevel);
            }
        }
    }
}