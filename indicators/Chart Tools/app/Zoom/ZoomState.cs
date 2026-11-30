using System.Collections.Generic;

namespace cAlgo.Ct.Zoom
{
    public class ZoomState
    {
        // Current zoom level
        public int CurrentZoomLevel { get; set; }

        // Step size for zoom operations (based on API docs)
        public int ZoomStep { get; set; }

        // Preset zoom levels (customizable, unlimited count)
        public List<int> ZoomLevels { get; set; }

        // Zoom boundaries (based on API docs)
        public int MinZoomLevel { get; set; }
        public int MaxZoomLevel { get; set; }

        public ZoomState()
        {
            ZoomStep = 5; // According to API docs, zoom changes in steps of 5
            ZoomLevels = new List<int> { 20, 50, 75, 100, 150, 200 }; // Default preset levels
            MinZoomLevel = 5; // Minimum zoom level
            MaxZoomLevel = 500; // Maximum zoom level
            CurrentZoomLevel = 100; // Default zoom level (updated by ZoomComponent)
        }
    }
}