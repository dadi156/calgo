using cAlgo.API;
using cAlgo.API.Indicators;
using cAlgo.API.Internals;
using System;

namespace cAlgo.Indicators
{
    /// <summary>
    /// Controller class for VWAP indicator - coordinates between model and view
    /// Optimized for performance with lazy calculation and efficient band updates
    /// </summary>
    public class VwapController
    {
        private readonly VwapModel _model;
        private readonly VwapView _view;
        private readonly DataSeries _source;
        private readonly Bars _bars;
        private readonly PeriodIconManager _periodIcons;

        private int _lastProcessedIndex = -1;
        private bool _needsFullRecalculation = false;

        // Display window: only bars from _displayStartIndex onward are drawn
        private readonly PeriodResolver _periodResolver;
        private int _periodsToShow;
        private int _displayStartIndex = 0;

        // Constants for optimization
        private const int DEFAULT_RECENT_BARS = 500;

        public VwapController(
            Bars bars,
            DataSeries source,
            IndicatorDataSeries vwapSeries,
            IndicatorDataSeries upperBandSeries,
            IndicatorDataSeries lowerBandSeries,
            IndicatorDataSeries fiboLevel886Series,
            IndicatorDataSeries fiboLevel764Series,
            IndicatorDataSeries fiboLevel628Series,
            IndicatorDataSeries fiboLevel382Series,
            IndicatorDataSeries fiboLevel236Series,
            IndicatorDataSeries fiboLevel114Series,
            PeriodResolver periodResolver,
            Chart chart,
            VwapResetPeriod resetPeriod,
            VwapBandType bandType,
            double stdDevMultiplier,
            int pivotDepth,
            bool showUpperBand,
            bool showLowerBand,
            int periodsToShow,
            DateTime? anchorPoint = null,
            DateTime? anchorEnd = null,
            PeriodIconManager periodIcons = null)
        {
            _bars = bars;
            _periodIcons = periodIcons;
            _source = source;
            _periodResolver = periodResolver;
            _periodsToShow = periodsToShow;

            // Initialize model and view
            _model = new VwapModel(
                bars,
                source,
                resetPeriod,
                stdDevMultiplier,
                bandType,
                pivotDepth,
                showUpperBand,
                showLowerBand,
                periodResolver,
                anchorPoint,
                anchorEnd);

            _view = new VwapView(
                chart,
                bars,
                vwapSeries,
                upperBandSeries,
                lowerBandSeries,
                fiboLevel886Series,
                fiboLevel764Series,
                fiboLevel628Series,
                fiboLevel382Series,
                fiboLevel236Series,
                fiboLevel114Series,
                bandType,
                showUpperBand,
                showLowerBand);
        }

        /// <summary>
        /// Initialize the indicator by processing historical data
        /// </summary>
        public void Initialize()
        {
            ProcessHistoricalData();
            _lastProcessedIndex = _bars.Count - 2;
        }

        /// <summary>
        /// Process historical data in an optimized way
        /// </summary>
        private void ProcessHistoricalData()
        {
            _periodIcons?.Clear();

            // Bars before this index are processed for calculation but not drawn
            _displayStartIndex = ComputeDisplayStartIndex(_bars.Count - 2);

            int batchSize = 100;

            for (int i = 0; i < _bars.Count - 1; i += batchSize)
            {
                int endBatch = Math.Min(i + batchSize, _bars.Count - 1);

                for (int j = i; j < endBatch; j++)
                {
                    ProcessBar(j);
                }
            }

            _periodIcons?.Draw();
        }

        /// <summary>
        /// Process a new calculation request
        /// </summary>
        public void Calculate(int index)
        {
            // New year: the anchored Year3/Year5/Year10 period boundaries shifted
            if (_periodResolver.RefreshBuckets())
            {
                ForceFullRecalculation();
                return;
            }

            if (_needsFullRecalculation)
            {
                ProcessHistoricalData();
                _lastProcessedIndex = _bars.Count - 2;
                _needsFullRecalculation = false;
                return;
            }

            for (int i = _lastProcessedIndex + 1; i < _bars.Count - 1; i++)
            {
                ProcessBar(i);

                // A new period started: roll the display window forward
                if (_model.IsPeriodStart)
                    UpdateDisplayWindow(i);

                _lastProcessedIndex = i;
            }

            _periodIcons?.Draw();
        }

        /// <summary>
        /// Process a single bar
        /// </summary>
        private void ProcessBar(int index)
        {
            if (index == _bars.Count - 1)
                return;

            _model.ProcessBar(index);

            // Outside the display window: processed for calculation only, not drawn
            if (index < _displayStartIndex)
            {
                _view.ClearSeries(index);
                return;
            }

            // Circle icon at the first bar of each period
            if (_model.IsPeriodStart)
                _periodIcons?.Add(index);

            // Disconnect lines at the period boundary: blank the last bar of the previous period
            if (_model.IsPeriodStart && index > 0)
            {
                _view.ClearSeries(index - 1);
            }

            if (_model.IsOutOfRange)
            {
                _view.ClearSeries(index);
            }
            else if (_bars.TickVolumes[index] == 0 && _bars.TimeFrame < TimeFrame.Weekly)
            {
                // A new period has no VWAP yet, so don't carry over the previous period's values
                if (_model.IsPeriodStart)
                    _view.ClearSeries(index);
                else
                    _view.CopyPreviousValues(index);
            }
            else
            {
                _view.UpdateSeries(
                    index,
                    _model.Vwap,
                    _model.UpperBand,
                    _model.LowerBand,
                    _model.FibLevel886,
                    _model.FibLevel764,
                    _model.FibLevel628,
                    _model.FibLevel382,
                    _model.FibLevel236,
                    _model.FibLevel114);
            }
        }

        /// <summary>
        /// Update the number of periods to draw and rebuild the outputs
        /// </summary>
        public void UpdatePeriodsToShow(int periodsToShow)
        {
            _periodsToShow = periodsToShow;
            ForceFullRecalculation();
        }

        /// <summary>
        /// Index of the first bar to draw so that only the last N periods are shown.
        /// Returns 0 when all periods are shown (negative setting, or AnchorPoint reset).
        /// A setting of 0 or 1 shows only the current period.
        /// </summary>
        private int ComputeDisplayStartIndex(int lastIndex)
        {
            if (_periodsToShow < 0 ||
                _periodResolver.EffectivePeriod == VwapResetPeriod.AnchorPoint ||
                lastIndex <= 0)
                return 0;

            int periodsToShow = Math.Max(1, _periodsToShow);
            int periodCount = 1;
            DateTime currentStart = _periodResolver.GetPeriodStartTime(_bars.OpenTimes[lastIndex]);

            for (int i = lastIndex - 1; i >= 0; i--)
            {
                DateTime start = _periodResolver.GetPeriodStartTime(_bars.OpenTimes[i]);
                if (start == currentStart)
                    continue;

                // Bar i belongs to an older period, so bar i + 1 is the first bar of the oldest shown period
                if (periodCount >= periodsToShow)
                    return i + 1;

                periodCount++;
                currentStart = start;
            }

            return 0;
        }

        /// <summary>
        /// Move the display window forward when a new period starts and blank the period that dropped out
        /// </summary>
        private void UpdateDisplayWindow(int lastIndex)
        {
            int newStart = ComputeDisplayStartIndex(lastIndex);
            if (newStart <= _displayStartIndex)
                return;

            for (int i = _displayStartIndex; i < newStart; i++)
                _view.ClearSeries(i);

            _displayStartIndex = newStart;
            _periodIcons?.RemoveBefore(_bars.OpenTimes[newStart]);
        }

        /// <summary>
        /// Update the indicator configuration
        /// </summary>
        public void UpdateConfiguration(
            VwapResetPeriod resetPeriod,
            VwapBandType bandType,
            int pivotDepth,
            bool showUpperBand,
            bool showLowerBand,
            DateTime? anchorPoint = null,
            DateTime? anchorEnd = null)
        {
            _model.UpdateConfiguration(resetPeriod, bandType, pivotDepth, showUpperBand, showLowerBand, anchorPoint, anchorEnd);

            bool bandMethodChanged = (_view.GetBandType() != bandType);

            if (bandMethodChanged)
            {
                _view.UpdateBandVisibility(bandType);
                _view.UpdateRecentBars(DEFAULT_RECENT_BARS);
            }

            bool needFullRecalc =
                resetPeriod != _model.GetResetPeriod() ||
                (anchorPoint != null && _model.GetAnchorPoint() != null && anchorPoint != _model.GetAnchorPoint());

            _needsFullRecalculation = needFullRecalc;
        }

        /// <summary>
        /// Update Fibonacci level visibility
        /// </summary>
        public void UpdateFiboLevelVisibility(
            bool showUpperBand,
            bool showLowerBand)
        {
            // Update visibility settings in the view
            _view.UpdateFiboLevelVisibility(
                showUpperBand,
                showLowerBand);

            // Update the most recent bars for immediate visual feedback
            _view.UpdateRecentBars(DEFAULT_RECENT_BARS);
        }

        /// <summary>
        /// Force a full recalculation of all data
        /// </summary>
        public void ForceFullRecalculation()
        {
            _model.Reset();
            ProcessHistoricalData();
            _lastProcessedIndex = _bars.Count - 2;
            _view.UpdateAllBars();
        }
    }
}
