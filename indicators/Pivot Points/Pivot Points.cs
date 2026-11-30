using cAlgo.API;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public partial class PivotPoints : Indicator
    {
        #region Parameters

        [Parameter("Timeframe", DefaultValue = "Weekly", Group = "Settings")]
        public TimeFrame PivotTimeframe { get; set; }

        [Parameter("Type", DefaultValue = PivotPointType.Fibonacci, Group = "Settings")]
        public PivotPointType SelectedPivotType { get; set; }

        [Parameter("Pivot to Draw", DefaultValue = 1, MinValue = 1, Group = "Settings")]
        public int PivotToDraw { get; set; }

        [Parameter("S/R Levels", DefaultValue = 1, MinValue = 0, MaxValue = 6, Group = "Settings")]
        public int SRLevelsToShow { get; set; }

        [Parameter("Label Display", DefaultValue = LabelDisplayMode.LabelOnly, Group = "Display")]
        public LabelDisplayMode LabelDisplayMode { get; set; }

        [Parameter("Pivot Color", DefaultValue = "FFDEB887", Group = "Display")]
        public Color PivotLineColor { get; set; }

        [Parameter("Resistance Color", DefaultValue = "FFDC143C", Group = "Display")]
        public Color ResistanceLineColor { get; set; }

        [Parameter("Support Color", DefaultValue = "FF2E8B57", Group = "Display")]
        public Color SupportLineColor { get; set; }

        #endregion
    }
}
