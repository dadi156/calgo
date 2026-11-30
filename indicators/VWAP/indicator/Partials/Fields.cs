using System;
using cAlgo.API;

namespace cAlgo.Indicators
{
    public partial class VWAP : Indicator
    {
        #region Fields

        private VwapController _controller;
        private VwapResetPeriod _previousResetPeriod;
        private VwapBandType _previousBandType;
        private int _previousPivotDepth;

        // Draggable anchors (AnchorPoint reset period)
        private AnchorIconManager _anchorIconManager;
        private DualAnchorIconManager _dualAnchorManager;

        // Static period start icons (all reset periods except AnchorPoint)
        private PeriodIconManager _periodIconManager;
        private System.Threading.Timer _pollTimer;
        private DateTime? _anchorStart;
        private DateTime? _anchorEnd;
        private const int ANCHOR_DEFAULT_BAR_OFFSET = 20;
        private const int ANCHOR_POLL_INTERVAL_MS = 100;
        private TimeFrame _previousTimeFrame;

        // Session configuration tracking
        private string _previousAsianSessionRange;
        private string _previousLondonSessionRange;
        private string _previousNewYorkSessionRange;
        private PeriodResolver _periodResolver;

        // Fields for tracking group visibility
        private BandVisibility _previousBandVisibility;
        private int _previousPeriodsToShow;

        // Field for error message display
        private ChartStaticText _errorText;
        private ChartStaticText _sessionInfoText;

        // Throttling mechanism for parameter updates
        private int _calculationCount = 0;
        private const int PARAMETER_UPDATE_THROTTLE = 10;

        #endregion
    }
}