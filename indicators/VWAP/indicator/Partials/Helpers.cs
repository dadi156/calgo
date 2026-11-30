using System;
using cAlgo.API;

namespace cAlgo.Indicators
{
    public partial class VWAP : Indicator
    {
        #region Helpers

        /// <summary>
        /// Update the session configuration in PeriodUtility
        /// </summary>
        private void UpdateSessionConfiguration()
        {
            // Session ranges are platform local time; the resolver converts them to UTC
            _periodResolver.UpdateSessionRanges(
                AsianSessionRange,
                LondonSessionRange,
                NewYorkSessionRange,
                Application.UserTimeOffset);
        }

        /// <summary>
        /// Show an error when the selected session range is invalid (Daily reset is used instead)
        /// </summary>
        private void ValidateSessionRange()
        {
            if (_periodResolver.HasInvalidSessionRange)
            {
                ShowError("VWAP Error: Invalid session range.\nExpected: hh:mm - hh:mm\nUsing Daily reset");
            }
            else
            {
                ClearError();
            }
        }

        /// <summary>
        /// Update the session/period information display
        /// </summary>
        private void UpdateSessionInfoDisplay()
        {
            // Clear existing text
            _sessionInfoText.Text = "";

            // Handle market sessions
            if (ResetPeriod == VwapResetPeriod.AsianSession ||
                ResetPeriod == VwapResetPeriod.LondonSession ||
                ResetPeriod == VwapResetPeriod.NewYorkSession)
            {
                string sessionName;

                switch (ResetPeriod)
                {
                    case VwapResetPeriod.AsianSession:
                        sessionName = "Asian";
                        break;
                    case VwapResetPeriod.LondonSession:
                        sessionName = "London";
                        break;
                    case VwapResetPeriod.NewYorkSession:
                        sessionName = "New York";
                        break;
                    default:
                        sessionName = "Unknown";
                        break;
                }

                int startHour;
                int durationHours;
                if (_periodResolver.EffectivePeriod != ResetPeriod ||
                    !_periodResolver.TryGetSessionRange(ResetPeriod, out startHour, out durationHours))
                {
                    _sessionInfoText.Text = $"{sessionName} Session VWAP unavailable\nUsing {_periodResolver.EffectivePeriod} reset";
                }
                else
                {
                    int endHour = (startHour + durationHours) % 24;
                    _sessionInfoText.Text = $"{sessionName} Session VWAP\n{startHour:D2}:00 - {endHour:D2}:00";
                }
            }
            // Handle draggable anchors
            else if (ResetPeriod == VwapResetPeriod.AnchorPoint && _anchorStart.HasValue)
            {
                DateTime from = _anchorStart.Value + Application.UserTimeOffset;
                string text = $"Anchored VWAP\nFrom {from:dd/MM HH:mm}";
                if (_anchorEnd.HasValue)
                {
                    DateTime to = _anchorEnd.Value + Application.UserTimeOffset;
                    text += $"\nTo {to:dd/MM HH:mm}";
                }
                _sessionInfoText.Text = text;
            }
            // Handle hourly periods
            else if (ResetPeriod == VwapResetPeriod.Hour1 ||
                ResetPeriod == VwapResetPeriod.Hour2 ||
                ResetPeriod == VwapResetPeriod.Hour3 ||
                ResetPeriod == VwapResetPeriod.Hour4 ||
                ResetPeriod == VwapResetPeriod.Hour6 ||
                ResetPeriod == VwapResetPeriod.Hour8 ||
                ResetPeriod == VwapResetPeriod.Hour12)
            {
                string periodName;

                switch (ResetPeriod)
                {
                    case VwapResetPeriod.Hour1: periodName = "1-Hour"; break;
                    case VwapResetPeriod.Hour2: periodName = "2-Hour"; break;
                    case VwapResetPeriod.Hour3: periodName = "3-Hour"; break;
                    case VwapResetPeriod.Hour4: periodName = "4-Hour"; break;
                    case VwapResetPeriod.Hour6: periodName = "6-Hour"; break;
                    case VwapResetPeriod.Hour8: periodName = "8-Hour"; break;
                    case VwapResetPeriod.Hour12: periodName = "12-Hour"; break;
                    default: periodName = "Hourly"; break;
                }

                _sessionInfoText.Text = $"{periodName} VWAP\nResets on broker {periodName} bars";
            }
        }

        /// <summary>
        /// Display an error message on the chart
        /// </summary>
        private void ShowError(string message)
        {
            if (_errorText != null)
            {
                _errorText.Text = message;
            }
        }

        /// <summary>
        /// Clear any displayed error message
        /// </summary>
        private void ClearError()
        {
            if (_errorText != null)
            {
                _errorText.Text = "";
            }
        }

        private bool IsAnchorMode => ResetPeriod == VwapResetPeriod.AnchorPoint;
        private bool IsDual => AnchorMode == AnchorMode.Dual;

        /// <summary>
        /// Start of the previous broker day (default start icon position in Dual mode)
        /// </summary>
        private DateTime? GetYesterdayStartTime()
        {
            try
            {
                Bars daily = MarketData.GetBars(TimeFrame.Daily, SymbolName);
                if (daily.Count >= 2)
                    return daily.OpenTimes[daily.Count - 2];
            }
            catch { }

            return null;
        }

        private void InitializeAnchorIcons()
        {
            Func<Color> color = () => VwapLine.LineOutput.Color;
            Func<int, double> snap = i => Source[i];

            if (IsDual)
            {
                _anchorIconManager = null;
                _dualAnchorManager = new DualAnchorIconManager(Chart, Bars, Tag, color, snap);
                _dualAnchorManager.AnchorsChanged += OnDualAnchorsChanged;

                var range = _dualAnchorManager.Initialize(ANCHOR_DEFAULT_BAR_OFFSET, GetYesterdayStartTime());
                _anchorStart = Bars.OpenTimes[range.startIndex];
                _anchorEnd = Bars.OpenTimes[range.endIndex];
            }
            else
            {
                _dualAnchorManager = null;
                _anchorIconManager = new AnchorIconManager(Chart, Bars, Tag, color, snap);
                _anchorIconManager.AnchorChanged += OnAnchorChanged;

                int index = _anchorIconManager.Initialize(ANCHOR_DEFAULT_BAR_OFFSET);
                _anchorStart = Bars.OpenTimes[index];
                _anchorEnd = null;
            }
        }

        private void StartAnchorPolling()
        {
            _pollTimer?.Dispose();
            _pollTimer = new System.Threading.Timer(
                _ =>
                {
                    try
                    {
                        BeginInvokeOnMainThread(() =>
                        {
                            if (IsDual)
                            {
                                _dualAnchorManager?.CheckPositionChanged();
                                _dualAnchorManager?.RefreshColor();
                            }
                            else
                            {
                                _anchorIconManager?.CheckPositionChanged();
                                _anchorIconManager?.RefreshColor();
                            }
                        });
                    }
                    catch { _pollTimer?.Dispose(); }
                },
                null,
                0,
                ANCHOR_POLL_INTERVAL_MS);
        }

        private void OnAnchorChanged(int newIndex)
        {
            ApplyAnchors(Bars.OpenTimes[newIndex], null);
        }

        private void OnDualAnchorsChanged(int startIndex, int endIndex)
        {
            ApplyAnchors(Bars.OpenTimes[startIndex], Bars.OpenTimes[endIndex]);
        }

        private void ApplyAnchors(DateTime start, DateTime? end)
        {
            if (_controller == null)
                return;

            _anchorStart = start;
            _anchorEnd = end;

            _controller.UpdateConfiguration(
                ResetPeriod,
                BandType,
                PivotDepth,
                IsUpperBandVisible,
                IsLowerBandVisible,
                start,
                end);
            _controller.ForceFullRecalculation();

            UpdateSessionInfoDisplay();
        }

        /// <summary>
        /// True when the upper band should be visible (Default or UpperBand)
        /// </summary>
        private bool IsUpperBandVisible =>
            BandVisibility == BandVisibility.Default || BandVisibility == BandVisibility.UpperBand;

        /// <summary>
        /// True when the lower band should be visible (Default or LowerBand)
        /// </summary>
        private bool IsLowerBandVisible =>
            BandVisibility == BandVisibility.Default || BandVisibility == BandVisibility.LowerBand;

        #endregion
    }
}
