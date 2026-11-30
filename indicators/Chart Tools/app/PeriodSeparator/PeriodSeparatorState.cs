using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Ct.PeriodSeparator
{
    public class PeriodSeparatorState
    {
        // Configuration properties
        public bool IsEnabled { get; set; }
        public PeriodType SelectedPeriodType { get; set; }
        public int SeparatorCount { get; set; }
        public LineStyle SeparatorLineStyle { get; set; }
        public bool ShowLabel { get; set; }
        public int SeparatorThickness { get; set; }
        public Color SeparatorColor { get; set; }
        public string FontFamily { get; set; }
        public int FontSize { get; set; }

        // Collection to store the line names for removal
        public List<string> SeparatorLineNames { get; private set; }

        public PeriodSeparatorState()
        {
            // Default values
            SelectedPeriodType = PeriodType.Monthly;
            SeparatorCount = 12;
            SeparatorLineStyle = LineStyle.DotsRare;
            ShowLabel = true;
            SeparatorThickness = 1;
            SeparatorColor = Color.Gray;
            FontFamily = "Bahnschrift";
            FontSize = 10;

            SeparatorLineNames = new List<string>();
        }
    }
}