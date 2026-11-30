using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using System;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Volume Weighted Average Price (VWAP) indicator with Fibonacci levels
    /// Main indicator class that implements the MVC pattern
    /// Optimized for performance with lazy calculation and efficient band updates
    /// </summary>
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None, AutoRescale = false)]
    public partial class VWAP : Indicator
    {
        #region Parameters

        [Parameter("Instance ID", DefaultValue = 1, MinValue = 1)]
        public int Tag { get; set; }

        [Parameter("Source", DefaultValue = "Typical", Group = "VWAP")]
        public DataSeries Source { get; set; }

        [Parameter("Reset Period", DefaultValue = VwapResetPeriod.Weekly, Group = "VWAP")]
        public VwapResetPeriod ResetPeriod { get; set; }

        [Parameter("Anchor Mode", DefaultValue = AnchorMode.Single, Group = "VWAP")]
        public AnchorMode AnchorMode { get; set; }

        [Parameter("Periods to Show", DefaultValue = 4, MinValue = -1, Group = "VWAP")]
        public int PeriodsToShow { get; set; }

        [Parameter("Bands Mode", DefaultValue = BandVisibility.Default, Group = "VWAP")]
        public BandVisibility BandVisibility { get; set; }

        [Parameter("Band Type", DefaultValue = VwapBandType.HighLowRange, Group = "Band Calculation")]
        public VwapBandType BandType { get; set; }

        [Parameter("Pivot S/R Depth", DefaultValue = 1, MinValue = 1, MaxValue = 3, Group = "Band Calculation")]
        public int PivotDepth { get; set; }

        [Parameter("StdDev Multiplier", DefaultValue = 1.618, Group = "Band Calculation")]
        public double StdDevMultiplier { get; set; }

        [Parameter("Asian Session", DefaultValue = "04:00 - 15:00", Group = "Time Settings")]
        public string AsianSessionRange { get; set; }

        [Parameter("London Session", DefaultValue = "14:00 - 22:00", Group = "Time Settings")]
        public string LondonSessionRange { get; set; }

        [Parameter("NY Session", DefaultValue = "19:00 - 04:00", Group = "Time Settings")]
        public string NewYorkSessionRange { get; set; }

        #endregion
    }
}
