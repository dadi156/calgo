using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Resolves period start times (UTC) from broker higher-timeframe bars and platform-local session hours
    /// </summary>
    public class PeriodResolver
    {
        private readonly Bars _bars;
        private readonly MarketData _marketData;

        private static readonly Regex SessionRangeRegex = new Regex(
    @"^\s*(\d{1,2})(?::\d{1,2})?\s*[-–]\s*(\d{1,2})(?::\d{1,2})?\s*$",
    RegexOptions.Compiled);

        private VwapResetPeriod _resetPeriod;
        private VwapResetPeriod _effectivePeriod;
        private DateTime? _anchorPoint; // UTC

        private TimeSpan _localOffset = TimeSpan.Zero;

        private int _asianStartHour;
        private int _asianDurationHours;
        private bool _asianValid;

        private int _londonStartHour;
        private int _londonDurationHours;
        private bool _londonValid;

        private int _newYorkStartHour;
        private int _newYorkDurationHours;
        private bool _newYorkValid;

        /// <summary>
        /// Reset period actually used for calculation (differs from the selected one on fallback)
        /// </summary>
        public VwapResetPeriod EffectivePeriod
        {
            get { return _effectivePeriod; }
        }

        /// <summary>
        /// True when a session period is selected but its range string is invalid
        /// </summary>
        public bool HasInvalidSessionRange { get; private set; }

        private Bars _htfBars;
        private TimeFrame _htfTimeFrame;

        // Period start times of the multi-month / multi-year periods (built from monthly bars)
        private readonly List<DateTime> _bucketStarts = new List<DateTime>();
        private int _bucketBarCount = -1;
        private int _anchorYear;

        public PeriodResolver(Bars bars, MarketData marketData)
        {
            _bars = bars;
            _marketData = marketData;
        }

        public void UpdateSessionRanges(string asianRange, string londonRange, string newYorkRange, TimeSpan localOffset)
        {
            _asianValid = TryParseSessionRange(asianRange, out _asianStartHour, out _asianDurationHours);
            _londonValid = TryParseSessionRange(londonRange, out _londonStartHour, out _londonDurationHours);
            _newYorkValid = TryParseSessionRange(newYorkRange, out _newYorkStartHour, out _newYorkDurationHours);
            _localOffset = localOffset;
            RefreshEffectivePeriod();
        }

        public void UpdateParameters(VwapResetPeriod resetPeriod, DateTime? anchorPoint)
        {
            _resetPeriod = resetPeriod;
            _anchorPoint = anchorPoint;
            RefreshEffectivePeriod();
            LoadHtfBars();
            RefreshBuckets(true);
        }

        /// <summary>
        /// Returns start hour and duration (platform local time) of the given session period.
        /// Returns false if the period is not a session or its range is invalid.
        /// </summary>
        public bool TryGetSessionRange(VwapResetPeriod period, out int startHour, out int durationHours)
        {
            switch (period)
            {
                case VwapResetPeriod.AsianSession:
                    startHour = _asianStartHour;
                    durationHours = _asianDurationHours;
                    return _asianValid;
                case VwapResetPeriod.LondonSession:
                    startHour = _londonStartHour;
                    durationHours = _londonDurationHours;
                    return _londonValid;
                case VwapResetPeriod.NewYorkSession:
                    startHour = _newYorkStartHour;
                    durationHours = _newYorkDurationHours;
                    return _newYorkValid;
                default:
                    startHour = 0;
                    durationHours = 0;
                    return false;
            }
        }

        /// <summary>
        /// True if the time falls inside the active session range (always true for non-session periods)
        /// </summary>
        public bool IsInSession(DateTime time)
        {
            int startHour;
            int durationHours;
            if (!TryGetSessionRange(_effectivePeriod, out startHour, out durationHours))
                return true;

            if (durationHours >= 24)
                return true;

            return time - GetSessionStart(time, startHour) < TimeSpan.FromHours(durationHours);
        }

        private static bool IsSessionPeriod(VwapResetPeriod period)
        {
            return period == VwapResetPeriod.AsianSession ||
                   period == VwapResetPeriod.LondonSession ||
                   period == VwapResetPeriod.NewYorkSession;
        }

        // Accepts "hh:mm - hh:mm" or "hh:mm-hh:mm" (minutes ignored, hour 24 = 00).
        // Start == end is treated as a full 24 hour session.
        private static bool TryParseSessionRange(string text, out int startHour, out int durationHours)
        {
            startHour = 0;
            durationHours = 0;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            Match match = SessionRangeRegex.Match(text);
            if (!match.Success)
                return false;

            int start = int.Parse(match.Groups[1].Value);
            int end = int.Parse(match.Groups[2].Value);
            if (start > 24 || end > 24)
                return false;

            start %= 24;
            end %= 24;

            startHour = start;
            durationHours = (end - start + 24) % 24;
            if (durationHours == 0)
                durationHours = 24;

            return true;
        }

        private void RefreshEffectivePeriod()
        {
            _effectivePeriod = _resetPeriod;
            HasInvalidSessionRange = false;

            if (!IsSessionPeriod(_resetPeriod))
                return;

            int startHour;
            int durationHours;
            bool valid = TryGetSessionRange(_resetPeriod, out startHour, out durationHours);
            HasInvalidSessionRange = !valid;

            // Invalid range, or chart timeframe too coarse for intraday sessions
            if (!valid || _bars.TimeFrame >= TimeFrame.Daily)
                _effectivePeriod = _bars.TimeFrame >= TimeFrame.Weekly ? VwapResetPeriod.Weekly : VwapResetPeriod.Daily;
        }

        public bool IsDifferentPeriod(DateTime currentTime, DateTime periodStartTime)
        {
            return GetPeriodStartTime(currentTime) != periodStartTime;
        }

        public DateTime GetPeriodStartTime(DateTime time)
        {
            switch (_effectivePeriod)
            {
                case VwapResetPeriod.AnchorPoint:
                    if (_anchorPoint.HasValue && time >= _anchorPoint.Value)
                        return _anchorPoint.Value;
                    return _bars.OpenTimes[0];

                case VwapResetPeriod.AsianSession:
                case VwapResetPeriod.LondonSession:
                case VwapResetPeriod.NewYorkSession:
                    int sessionStartHour;
                    int sessionDurationHours;
                    TryGetSessionRange(_effectivePeriod, out sessionStartHour, out sessionDurationHours);
                    return GetSessionStart(time, sessionStartHour);

                case VwapResetPeriod.Year1:
                    return GetYearStart(time);

                case VwapResetPeriod.Month3:
                case VwapResetPeriod.Month6:
                case VwapResetPeriod.Year3:
                case VwapResetPeriod.Year5:
                case VwapResetPeriod.Year10:
                    return GetBucketStart(time);

                default:
                    return GetHtfBarStart(time);
            }
        }

        private DateTime GetSessionStart(DateTime time, int sessionHour)
        {
            DateTime local = time + _localOffset;
            DateTime start = local.Date.AddHours(sessionHour);
            if (local < start)
                start = start.AddDays(-1);

            return start - _localOffset;
        }

        private DateTime GetHtfBarStart(DateTime time)
        {
            if (_htfBars == null || _htfBars.Count == 0)
                return time.Date;

            if (time < _htfBars.OpenTimes[0])
                return _htfBars.OpenTimes[0];

            int index = _htfBars.OpenTimes.GetIndexByTime(time);
            if (index < 0)
                return _htfBars.OpenTimes[0];

            return _htfBars.OpenTimes[index];
        }

        private DateTime GetYearStart(DateTime time)
        {
            if (_htfBars == null || _htfBars.Count == 0)
                return new DateTime(time.Year, 1, 1);

            if (time < _htfBars.OpenTimes[0])
                return _htfBars.OpenTimes[0];

            int index = _htfBars.OpenTimes.GetIndexByTime(time);
            if (index < 0)
                return _htfBars.OpenTimes[0];

            int year = GetMonthlyBarYear(index);
            while (index > 0 && GetMonthlyBarYear(index - 1) == year)
                index--;

            return _htfBars.OpenTimes[index];
        }

        // Monthly bars can open on the last day of the previous month (broker day rollover),
        // so the year is taken from the middle of the bar instead of its open time
        private int GetMonthlyBarYear(int index)
        {
            return _htfBars.OpenTimes[index].AddDays(15).Year;
        }

        private static bool IsBucketPeriod(VwapResetPeriod period)
        {
            return period == VwapResetPeriod.Month3 ||
                   period == VwapResetPeriod.Month6 ||
                   period == VwapResetPeriod.Year3 ||
                   period == VwapResetPeriod.Year5 ||
                   period == VwapResetPeriod.Year10;
        }

        private static int GetBucketSize(VwapResetPeriod period)
        {
            switch (period)
            {
                case VwapResetPeriod.Month3: return 3;
                case VwapResetPeriod.Month6: return 6;
                case VwapResetPeriod.Year3: return 3;
                case VwapResetPeriod.Year5: return 5;
                case VwapResetPeriod.Year10: return 10;
                default: return 1;
            }
        }

        /// <summary>
        /// Rebuilds the period start times of Month3/Month6/Year3/Year5/Year10 from the monthly bars.
        /// Month periods are calendar aligned (Jan/Apr/Jul/Oct and Jan/Jul).
        /// Year periods are anchored to the current year: the last period ends with the current year.
        /// Returns true when the anchor year moved (new year), which shifts every period boundary
        /// and requires a full recalculation.
        /// </summary>
        public bool RefreshBuckets(bool force = false)
        {
            if (!IsBucketPeriod(_effectivePeriod) || _htfBars == null || _htfBars.Count == 0)
            {
                _bucketStarts.Clear();
                _bucketBarCount = -1;
                return false;
            }

            if (!force && _htfBars.Count == _bucketBarCount)
                return false;

            bool hadBuckets = _bucketBarCount >= 0;
            int previousAnchorYear = _anchorYear;
            bool isYearPeriod = _effectivePeriod == VwapResetPeriod.Year3 ||
                                _effectivePeriod == VwapResetPeriod.Year5 ||
                                _effectivePeriod == VwapResetPeriod.Year10;
            int size = GetBucketSize(_effectivePeriod);

            _bucketBarCount = _htfBars.Count;
            _anchorYear = GetMonthlyBarYear(_htfBars.Count - 1);
            _bucketStarts.Clear();

            int previousKey = int.MinValue;
            for (int i = 0; i < _htfBars.Count; i++)
            {
                int key;
                if (isYearPeriod)
                {
                    key = (_anchorYear - GetMonthlyBarYear(i)) / size;
                }
                else
                {
                    DateTime middle = _htfBars.OpenTimes[i].AddDays(15);
                    key = (middle.Year * 12 + middle.Month - 1) / size;
                }

                if (key != previousKey)
                {
                    _bucketStarts.Add(_htfBars.OpenTimes[i]);
                    previousKey = key;
                }
            }

            return hadBuckets && isYearPeriod && _anchorYear != previousAnchorYear;
        }

        private DateTime GetBucketStart(DateTime time)
        {
            if (_bucketStarts.Count == 0)
                return time.Date;

            int index = _bucketStarts.BinarySearch(time);
            if (index < 0)
                index = ~index - 1;
            if (index < 0)
                index = 0;

            return _bucketStarts[index];
        }

        private void LoadHtfBars()
        {
            TimeFrame timeFrame;
            if (!TryGetHtfTimeFrame(_effectivePeriod, out timeFrame))
            {
                _htfBars = null;
                return;
            }

            if (_htfBars != null && _htfTimeFrame == timeFrame)
                return;

            _htfTimeFrame = timeFrame;
            _htfBars = _marketData.GetBars(timeFrame, _bars.SymbolName);

            // Make sure the higher timeframe history covers the whole chart history
            while (_htfBars.Count > 0 &&
                   _htfBars.OpenTimes[0] > _bars.OpenTimes[0] &&
                   _htfBars.LoadMoreHistory() > 0)
            {
            }
        }

        private static bool TryGetHtfTimeFrame(VwapResetPeriod period, out TimeFrame timeFrame)
        {
            switch (period)
            {
                case VwapResetPeriod.Hour1: timeFrame = TimeFrame.Hour; return true;
                case VwapResetPeriod.Hour2: timeFrame = TimeFrame.Hour2; return true;
                case VwapResetPeriod.Hour3: timeFrame = TimeFrame.Hour3; return true;
                case VwapResetPeriod.Hour4: timeFrame = TimeFrame.Hour4; return true;
                case VwapResetPeriod.Hour6: timeFrame = TimeFrame.Hour6; return true;
                case VwapResetPeriod.Hour8: timeFrame = TimeFrame.Hour8; return true;
                case VwapResetPeriod.Hour12: timeFrame = TimeFrame.Hour12; return true;
                case VwapResetPeriod.Daily: timeFrame = TimeFrame.Daily; return true;
                case VwapResetPeriod.Weekly: timeFrame = TimeFrame.Weekly; return true;
                case VwapResetPeriod.Month1:
                case VwapResetPeriod.Year1:
                case VwapResetPeriod.Month3:
                case VwapResetPeriod.Month6:
                case VwapResetPeriod.Year3:
                case VwapResetPeriod.Year5:
                case VwapResetPeriod.Year10: timeFrame = TimeFrame.Monthly; return true;
                default: timeFrame = null; return false;
            }
        }
    }
}