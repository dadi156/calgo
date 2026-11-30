using System;
using cAlgo.API;

namespace cAlgo.Indicators
{
    public partial class VWAP : Indicator
    {
        #region Initialize

        protected override void Initialize()
        {
            // Initialize error and session info text
            _errorText = Chart.DrawStaticText("VWAP_ErrorMessage", "",
                VerticalAlignment.Bottom,
                HorizontalAlignment.Center,
                Color.Red);
            _errorText.FontFamily = "Consolas";
            _errorText.FontSize = 11;

            _sessionInfoText = Chart.DrawStaticText("VWAP_SessionInfo", "",
                VerticalAlignment.Bottom,
                HorizontalAlignment.Right,
                Color.Gray);
            _sessionInfoText.FontFamily = "Consolas";
            _sessionInfoText.FontSize = 9;

            // Create the period resolver and update session configuration
            _periodResolver = new PeriodResolver(Bars, MarketData);
            UpdateSessionConfiguration();

            // Anchor icons are only used by the AnchorPoint reset period
            DateTime? anchorPoint = null;
            DateTime? anchorEnd = null;
            PeriodIconManager.RemoveAll(Chart, Tag);
            if (IsAnchorMode)
            {
                _periodIconManager = null;
                InitializeAnchorIcons();
                anchorPoint = _anchorStart;
                anchorEnd = _anchorEnd;
            }
            else
            {
                AnchorIconManager.RemoveAll(Chart, Tag);
                _periodIconManager = new PeriodIconManager(Chart, Bars, Tag, () => VwapLine.LineOutput.Color, i => Source[i]);
            }

            _periodResolver.UpdateParameters(ResetPeriod, anchorPoint);
            ValidateSessionRange();

            // Initialize the MVC components
            _controller = new VwapController(
                Bars,
                Source,
                VwapLine,
                UpperBand,
                LowerBand,
                FiboLevel886,
                FiboLevel764,
                FiboLevel628,
                FiboLevel382,
                FiboLevel236,
                FiboLevel114,
                _periodResolver,
                Chart,
                ResetPeriod,
                BandType,
                StdDevMultiplier,
                PivotDepth,
                IsUpperBandVisible,
                IsLowerBandVisible,
                PeriodsToShow,
                anchorPoint,
                anchorEnd,
                _periodIconManager);

            // Process historical data
            _controller.Initialize();

            if (IsAnchorMode)
                StartAnchorPolling();

            // Store initial parameter values
            _previousResetPeriod = ResetPeriod;
            _previousBandType = BandType;
            _previousPivotDepth = PivotDepth;
            _previousTimeFrame = TimeFrame;

            // Store initial session configuration
            _previousAsianSessionRange = AsianSessionRange;
            _previousLondonSessionRange = LondonSessionRange;
            _previousNewYorkSessionRange = NewYorkSessionRange;

            // Store initial group visibility parameters
            _previousBandVisibility = BandVisibility;
            _previousPeriodsToShow = PeriodsToShow;

            // Display session information
            UpdateSessionInfoDisplay();
        }

        #endregion

        #region Calculate

        public override void Calculate(int index)
        {
            // Increment calculation counter for throttling
            _calculationCount++;

            // Check if timeframe changed
            bool timeframeChanged = TimeFrame != _previousTimeFrame;
            if (timeframeChanged)
            {
                _controller.ForceFullRecalculation();
                _previousTimeFrame = TimeFrame;
                return;
            }

            // Check if parameters changed
            bool checkParameters = (_calculationCount % PARAMETER_UPDATE_THROTTLE == 0);
            bool parametersChanged = false;
            bool visibilityChanged = false;
            bool sessionConfigChanged = false;

            if (checkParameters)
            {
                _periodIconManager?.RefreshColor();

                parametersChanged = ResetPeriod != _previousResetPeriod ||
                    BandType != _previousBandType ||
                    PivotDepth != _previousPivotDepth;

                // Check session configuration changes
                sessionConfigChanged =
                    AsianSessionRange != _previousAsianSessionRange ||
                    LondonSessionRange != _previousLondonSessionRange ||
                    NewYorkSessionRange != _previousNewYorkSessionRange;

                // Check visibility parameters
                visibilityChanged = BandVisibility != _previousBandVisibility;

                // Handle session configuration changes
                if (sessionConfigChanged)
                {
                    UpdateSessionConfiguration();
                    _previousAsianSessionRange = AsianSessionRange;
                    _previousLondonSessionRange = LondonSessionRange;
                    _previousNewYorkSessionRange = NewYorkSessionRange;
                    ValidateSessionRange();
                    UpdateSessionInfoDisplay();
                    _controller.ForceFullRecalculation();
                }

                // Handle parameter changes
                if (parametersChanged)
                {
                    _controller.UpdateConfiguration(
                        ResetPeriod,
                        BandType,
                        PivotDepth,
                        IsUpperBandVisible,
                        IsLowerBandVisible,
                        IsAnchorMode ? _anchorStart : null,
                        IsAnchorMode ? _anchorEnd : null);

                    _previousResetPeriod = ResetPeriod;
                    _previousBandType = BandType;
                    _previousPivotDepth = PivotDepth;

                    ValidateSessionRange();
                    UpdateSessionInfoDisplay();
                }

                // Handle visibility changes
                if (visibilityChanged)
                {
                    _controller.UpdateFiboLevelVisibility(
                        IsUpperBandVisible,
                        IsLowerBandVisible);

                    // Update previous group value
                    _previousBandVisibility = BandVisibility;
                }

                // Handle periods-to-show changes
                if (PeriodsToShow != _previousPeriodsToShow)
                {
                    _controller.UpdatePeriodsToShow(PeriodsToShow);
                    _previousPeriodsToShow = PeriodsToShow;
                }
            }

            // Weekly timeframe adjustments
            if (TimeFrame >= TimeFrame.Weekly && index > 0 && index < Bars.Count)
            {
                if (ResetPeriod == VwapResetPeriod.Daily ||
                    ResetPeriod == VwapResetPeriod.Hour1 ||
                    ResetPeriod == VwapResetPeriod.Hour2 ||
                    ResetPeriod == VwapResetPeriod.Hour3 ||
                    ResetPeriod == VwapResetPeriod.Hour4 ||
                    ResetPeriod == VwapResetPeriod.Hour6 ||
                    ResetPeriod == VwapResetPeriod.Hour8 ||
                    ResetPeriod == VwapResetPeriod.Hour12)
                {
                    ResetPeriod = VwapResetPeriod.Weekly;
                    _controller.UpdateConfiguration(
                        ResetPeriod,
                        BandType,
                        PivotDepth,
                        IsUpperBandVisible,
                        IsLowerBandVisible,
                        null,
                        null);
                    UpdateSessionInfoDisplay();
                }
            }

            // Delegate calculation to controller
            _controller.Calculate(index);
        }

        #endregion

        protected override void OnDestroy()
        {
            _pollTimer?.Dispose();
            _anchorIconManager?.Detach();
            _dualAnchorManager?.Detach();
        }
    }
}