using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.PeriodSeparator
{
    public sealed class PeriodSeparatorComponent : IComponent
    {
        private readonly Chart _chart;
        private readonly Bars _bars;
        private readonly PeriodSeparatorState _state;
        private readonly MarketData _marketData;

        private DateTime _lastUpdateTime = DateTime.MinValue;
        private DateTime _visibleStartTime = DateTime.MinValue;
        private DateTime _visibleEndTime = DateTime.MaxValue;
        private PeriodType? _lastResolvedType;
        private TimeFrame _lastTimeFrame;

        public PeriodSeparatorComponent(IndicatorHost host, PeriodSeparatorState state)
        {
            _chart = host.Chart;
            _bars = host.Bars;
            _state = state;
            _marketData = host.MarketData;
        }

        // ─── IComponent ───────────────────────────────────────────────────────

        public void Initialize()
        {
            _lastTimeFrame = _chart.TimeFrame;
            _chart.ZoomChanged += OnChartZoomChanged;
            _chart.ScrollChanged += OnChartScrollChanged;
            UpdateSeparators();
        }

        // Timeframe change: redraw for the new bars
        public void Calculate(int index)
        {
            if (_chart.TimeFrame == _lastTimeFrame)
                return;

            _lastTimeFrame = _chart.TimeFrame;
            UpdateSeparators();
        }

        public void Dispose()
        {
            _chart.ZoomChanged -= OnChartZoomChanged;
            _chart.ScrollChanged -= OnChartScrollChanged;
            RemoveAll();
        }

        private void OnChartZoomChanged(ChartZoomEventArgs args) => UpdateSeparators();

        private void OnChartScrollChanged(ChartScrollEventArgs args) => UpdateSeparators();

        public void UpdateSeparators()
        {
            try
            {
                // If separators are disabled, just clear separators and return
                if (!_state.IsEnabled)
                {
                    ClearSeparators();
                    return;
                }

                // Get visible bars range (clamped to existing bars; chart can show empty space beyond the first/last bar)
                if (_bars.Count == 0 || _chart.LastVisibleBarIndex < 0 || _chart.FirstVisibleBarIndex >= _bars.Count)
                {
                    return; // No visible bars
                }

                int firstVisibleBarIndex = Math.Max(0, _chart.FirstVisibleBarIndex);
                int lastVisibleBarIndex = Math.Min(_bars.Count - 1, _chart.LastVisibleBarIndex);

                DateTime startTime = _bars.OpenTimes[firstVisibleBarIndex];
                DateTime endTime = _bars.OpenTimes[lastVisibleBarIndex];

                // Always update when the visible range changes (dynamic behavior)
                PeriodType resolvedType = ResolvePeriodType();
                bool shouldUpdate = startTime != _visibleStartTime || endTime != _visibleEndTime ||
                                    resolvedType != _lastResolvedType ||
                                    _lastUpdateTime == DateTime.MinValue; // Also update on first run

                if (shouldUpdate)
                {
                    // Clear existing separators
                    ClearSeparators();

                    // Calculate separator times based on period type
                    List<DateTime> separatorTimes = CalculateSeparatorTimes(startTime, endTime);

                    // Draw the separators
                    DrawSeparators(separatorTimes);

                    // Update state tracking variables
                    _lastUpdateTime = DateTime.Now;
                    _visibleStartTime = startTime;
                    _visibleEndTime = endTime;
                    _lastResolvedType = resolvedType;
                }
            }
            catch (Exception)
            {
                // Silently handle exceptions
            }
        }

        private PeriodType ResolvePeriodType()
        {
            if (_state.SelectedPeriodType != PeriodType.Auto)
                return _state.SelectedPeriodType;

            TimeFrame tf = _chart.TimeFrame;

            // Weekly, Monthly -> Yearly
            if (tf == TimeFrame.Weekly || tf == TimeFrame.Monthly ||
                tf == TimeFrame.HeikinWeekly || tf == TimeFrame.HeikinMonthly)
                return PeriodType.Yearly;

            // Daily, Day2, Day3 -> Monthly
            if (tf == TimeFrame.Daily || tf == TimeFrame.Day2 || tf == TimeFrame.Day3 ||
                tf == TimeFrame.HeikinDaily || tf == TimeFrame.HeikinDay2 || tf == TimeFrame.HeikinDay3)
                return PeriodType.Monthly;

            // Hours -> Weekly
            if (tf == TimeFrame.Hour || tf == TimeFrame.Hour2 || tf == TimeFrame.Hour3 ||
                tf == TimeFrame.Hour4 || tf == TimeFrame.Hour6 || tf == TimeFrame.Hour8 ||
                tf == TimeFrame.Hour12 ||
                tf == TimeFrame.HeikinHour || tf == TimeFrame.HeikinHour2 || tf == TimeFrame.HeikinHour3 ||
                tf == TimeFrame.HeikinHour4 || tf == TimeFrame.HeikinHour6 || tf == TimeFrame.HeikinHour8 ||
                tf == TimeFrame.HeikinHour12)
                return PeriodType.Weekly;

            // Minutes (and anything else) -> Daily
            return PeriodType.Daily;
        }

        private List<DateTime> CalculateSeparatorTimes(DateTime startTime, DateTime endTime)
        {
            List<DateTime> times = new List<DateTime>();

            if (!_state.IsEnabled)
                return times;

            try
            {
                switch (ResolvePeriodType())
                {
                    case PeriodType.Daily:
                        {
                            var htfBars = _marketData.GetBars(TimeFrame.Daily);
                            for (int i = htfBars.Count - 1; i >= 0 && times.Count < _state.SeparatorCount; i--)
                            {
                                DateTime t = htfBars.OpenTimes[i];
                                if (t > endTime) continue;
                                if (t < startTime) break;
                                times.Add(t);
                            }
                            break;
                        }
                    case PeriodType.Weekly:
                        {
                            var htfBars = _marketData.GetBars(TimeFrame.Weekly);
                            for (int i = htfBars.Count - 1; i >= 0 && times.Count < _state.SeparatorCount; i--)
                            {
                                DateTime t = htfBars.OpenTimes[i];
                                if (t > endTime) continue;
                                if (t < startTime) break;
                                times.Add(t);
                            }
                            break;
                        }
                    case PeriodType.Monthly:
                    case PeriodType.Month3:
                    case PeriodType.Month6:
                    case PeriodType.Yearly:
                    case PeriodType.Year5:
                    case PeriodType.Year10:
                        {
                            // Calendar periods: t = first trading day of the month (resolved from Daily bars)
                            var htfBars = _marketData.GetBars(TimeFrame.Monthly);
                            var dailyBars = _marketData.GetBars(TimeFrame.Daily);
                            for (int i = htfBars.Count - 1; i >= 0 && times.Count < _state.SeparatorCount; i--)
                            {
                                DateTime t = ResolveMonthStartTime(htfBars.OpenTimes[i], dailyBars);
                                if (t < _bars.OpenTimes[0]) break;

                                // Compare using the chart bar that contains t (t can fall inside the last visible bar)
                                DateTime barTime = FindContainingBarTime(t);
                                if (barTime > endTime) continue;
                                if (barTime < startTime) break;

                                if (MatchesCalendarPeriod(ToCalendarMonth(t)))
                                    times.Add(t);
                            }
                            break;
                        }
                }
            }
            catch (Exception)
            {
                // Silently handle exceptions
            }

            return times;
        }

        private void DrawSeparators(List<DateTime> separatorTimes)
        {
            // Calculate label Y position at the bottom of visible chart
            double labelYPosition = CalculateLabelYPosition();

            foreach (DateTime time in separatorTimes)
            {
                // Calendar periods: bar containing the first trading day of the month (time is already resolved); others: closest bar
                DateTime actualTime = IsCalendarPeriod()
                    ? FindContainingBarTime(time)
                    : FindClosestBarTime(time);

                // Draw the vertical line
                string lineName = $"PeriodSeparator_{time.Ticks}";
                _chart.DrawVerticalLine(lineName, actualTime,
                    _state.SeparatorColor,
                    _state.SeparatorThickness,
                    _state.SeparatorLineStyle);

                // Store the line name for later removal
                _state.SeparatorLineNames.Add(lineName);

                // Draw the label (optional)
                if (!_state.ShowLabel)
                    continue;

                string labelName = $"PeriodSeparatorLabel_{time.Ticks}";

                // Format the label text based on period type
                string labelText = FormatLabelText(IsCalendarPeriod() ? ToCalendarMonth(time) : time.AddHours(12).Date);

                // Draw the label at the bottom of the chart
                var _label = _chart.DrawText(labelName, labelText, actualTime, labelYPosition, _state.SeparatorColor);

                _label.FontFamily = _state.FontFamily;
                _label.FontSize = _state.FontSize;
                _label.VerticalAlignment = VerticalAlignment.Top;
                _label.HorizontalAlignment = HorizontalAlignment.Center;

                // Store the label name for later removal
                _state.SeparatorLineNames.Add(labelName);
            }
        }

        private double CalculateLabelYPosition()
        {
            try
            {
                // Get visible bars range (clamped to existing bars)
                int firstVisibleBarIndex = Math.Max(0, _chart.FirstVisibleBarIndex);
                int lastVisibleBarIndex = Math.Min(_bars.Count - 1, _chart.LastVisibleBarIndex);

                if (lastVisibleBarIndex < firstVisibleBarIndex)
                {
                    // Fall back to a default - calculate min value manually from all available bars
                    double allBarsMin = double.MaxValue;
                    for (int i = 0; i < _bars.Count; i++)
                    {
                        allBarsMin = Math.Min(allBarsMin, _bars.LowPrices[i]);
                    }
                    return allBarsMin;
                }

                // Find the minimum price in the visible range
                double minPrice = double.MaxValue;
                double maxPrice = double.MinValue;
                for (int i = firstVisibleBarIndex; i <= lastVisibleBarIndex && i < _bars.Count; i++)
                {
                    minPrice = Math.Min(minPrice, _bars.LowPrices[i]);
                    maxPrice = Math.Max(maxPrice, _bars.HighPrices[i]);
                }

                // Add a small offset below the chart
                double priceRange = maxPrice - minPrice;
                double offset = priceRange * 0.02; // 2% of price range

                return minPrice - offset;
            }
            catch (Exception)
            {
                // If anything goes wrong, calculate a reasonable default
                double defaultMin = double.MaxValue;
                for (int i = 0; i < _bars.Count; i++)
                {
                    defaultMin = Math.Min(defaultMin, _bars.LowPrices[i]);
                }
                return defaultMin;
            }
        }

        private string FormatLabelText(DateTime time)
        {
            try
            {
                // Use format based on period type
                switch (ResolvePeriodType())
                {
                    case PeriodType.Daily:
                    case PeriodType.Weekly:
                        return time.ToString("dd MMM");  // Day Month: 03 May
                    case PeriodType.Monthly:
                    case PeriodType.Month3:
                    case PeriodType.Month6:
                        return time.ToString("MMM yyyy");  // Month Year: May 2025
                    case PeriodType.Yearly:
                    case PeriodType.Year5:
                    case PeriodType.Year10:
                        return time.ToString("yyyy");  // Year only: 2025
                    default:
                        return time.ToString("dd MMM");
                }
            }
            catch (Exception)
            {
                // If format fails, return a simple string
                return time.ToShortDateString();
            }
        }

        private bool IsCalendarPeriod()
        {
            PeriodType type = ResolvePeriodType();
            return type == PeriodType.Monthly || type == PeriodType.Month3 || type == PeriodType.Month6 ||
                   type == PeriodType.Yearly || type == PeriodType.Year5 || type == PeriodType.Year10;
        }

        private static DateTime ToCalendarMonth(DateTime t)
        {
            // Monthly bar OpenTime can sit slightly before/after the 1st (broker session alignment); +12h rounds to the correct calendar month
            DateTime r = t.AddHours(12);
            return new DateTime(r.Year, r.Month, 1);
        }

        private bool MatchesCalendarPeriod(DateTime c)
        {
            switch (ResolvePeriodType())
            {
                case PeriodType.Month3: return (c.Month - 1) % 3 == 0;
                case PeriodType.Month6: return (c.Month - 1) % 6 == 0;
                case PeriodType.Yearly: return c.Month == 1;
                case PeriodType.Year5: return c.Month == 1 && c.Year % 5 == 0;
                case PeriodType.Year10: return c.Month == 1 && c.Year % 10 == 0;
                default: return true; // Monthly
            }
        }

        private DateTime ResolveMonthStartTime(DateTime monthlyTime, Bars dailyBars)
        {
            // First Daily bar of the calendar month (monthlyTime can be the 1st even if trading starts later)
            DateTime threshold = ToCalendarMonth(monthlyTime).AddHours(-12);
            int low = 0;
            int high = dailyBars.Count - 1;
            int found = -1;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                if (dailyBars.OpenTimes[mid] >= threshold)
                {
                    found = mid;
                    high = mid - 1;
                }
                else
                {
                    low = mid + 1;
                }
            }

            // Daily history doesn't cover this month: fall back to the Monthly bar time
            if (found < 0 || dailyBars.OpenTimes[found] - threshold > TimeSpan.FromDays(10))
                return monthlyTime;

            return dailyBars.OpenTimes[found];
        }

        private DateTime FindContainingBarTime(DateTime targetTime)
        {
            if (_bars.Count == 0)
                return DateTime.UtcNow;

            if (targetTime <= _bars.OpenTimes[0])
                return _bars.OpenTimes[0];

            // Last chart bar with OpenTime <= targetTime
            int low = 0;
            int high = _bars.Count - 1;

            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                if (_bars.OpenTimes[mid] <= targetTime)
                    low = mid;
                else
                    high = mid - 1;
            }

            return _bars.OpenTimes[low];
        }

        private DateTime FindClosestBarTime(DateTime targetTime)
        {
            try
            {
                // Need to implement manual search since GetIndexByTime isn't available on Bars
                // Find the closest bar to the target time
                if (_bars.Count == 0)
                    return DateTime.UtcNow;

                // If target time is before the first bar, return the first bar time
                if (targetTime < _bars.OpenTimes[0])
                    return _bars.OpenTimes[0];

                // If target time is after the last bar, return the last bar time
                if (targetTime > _bars.OpenTimes[_bars.Count - 1])
                    return _bars.OpenTimes[_bars.Count - 1];

                // Binary search to find the closest bar
                int low = 0;
                int high = _bars.Count - 1;

                while (low <= high)
                {
                    int mid = (low + high) / 2;

                    if (_bars.OpenTimes[mid] == targetTime)
                    {
                        // Exact match found
                        return _bars.OpenTimes[mid];
                    }

                    if (_bars.OpenTimes[mid] < targetTime)
                    {
                        low = mid + 1;
                    }
                    else
                    {
                        high = mid - 1;
                    }
                }

                // At this point, low > high
                // Compare the distance between target time and nearest bars
                int beforeIndex = Math.Max(0, high);
                int afterIndex = Math.Min(_bars.Count - 1, low);

                TimeSpan beforeDiff = targetTime - _bars.OpenTimes[beforeIndex];
                TimeSpan afterDiff = _bars.OpenTimes[afterIndex] - targetTime;

                // Return the closer bar time
                return beforeDiff <= afterDiff ? _bars.OpenTimes[beforeIndex] : _bars.OpenTimes[afterIndex];
            }
            catch (Exception)
            {
                // If anything goes wrong, just return the first bar time
                if (_bars.Count > 0)
                {
                    return _bars.OpenTimes[0];
                }

                // If no bars are available, return the current time
                return DateTime.UtcNow;
            }
        }

        private void ClearSeparators()
        {
            // Remove all existing separator lines
            foreach (string lineName in _state.SeparatorLineNames)
            {
                _chart.RemoveObject(lineName);
            }

            // Clear the collection
            _state.SeparatorLineNames.Clear();
        }

        public void RemoveAll()
        {
            try
            {
                ClearSeparators();
            }
            catch (Exception)
            {
                // Silently handle exceptions
            }
        }

        public void SetPeriodType(PeriodType periodType)
        {
            _state.SelectedPeriodType = periodType;
            UpdateSeparators();
        }

        public void SetSeparatorCount(int count)
        {
            _state.SeparatorCount = Math.Max(1, count);
            UpdateSeparators();
        }
    }
}
