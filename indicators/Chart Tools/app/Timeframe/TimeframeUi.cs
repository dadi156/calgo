using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.Timeframe
{
    public sealed class TimeframeUi : IUiContributor
    {
        private readonly Chart _chart;
        private readonly TimeframeComponent _timeframe;
        private readonly TimeframeCatalog _catalog;
        private readonly UiFactory _factory;
        private readonly UiPanel _panel;
        private StackPanel _mainPanel;
        private Dictionary<TimeFrame, Button> _timeframeButtonMap;
        private readonly List<StackPanel> _rowPanels = new List<StackPanel>();

        private readonly ButtonTheme _theme;

        // Button size adjustments for range timeframes (they can have longer text)
        private readonly int _standardButtonWidth = 30;
        private readonly int _wideButtonWidth = 38;

        public TimeframeUi(IndicatorHost host, TimeframeComponent timeframe, UiFactory factory, UiPanel panel)
        {
            _chart = host.Chart;
            _timeframe = timeframe;
            _catalog = timeframe.Catalog;
            _factory = factory;
            _theme = factory.Theme;
            _panel = panel;
            _timeframeButtonMap = new Dictionary<TimeFrame, Button>();
        }

        // The 🕒 toggle button. The timeframe rows live in their own floating panel (accordion section).
        public IEnumerable<UiItem> BuildControls()
        {
            var items = new List<UiItem>();
            if (_catalog.EnabledTypeCount == 0)
                return items;

            BuildRows();
            ApplyPosition();
            _timeframe.TimeFrameChanged += UpdateButtonColors;

            var toggle = _factory.CreateToggleButton("🕒", 10);
            _panel.RegisterSection(UiSection.Timeframe, _mainPanel, toggle);

            items.Add(new UiItem(UiOrder.TimeframeToggle, toggle));
            return items;
        }

        private void BuildRows()
        {
            // Create main container panel
            _mainPanel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Orientation = Orientation.Vertical,
                Margin = new Thickness(0, 27, 21, 0),
                MinHeight = 47
            };

            // Group timeframes and create UI sections
            var timeframeGroups = _catalog.GetTimeframeGroups();

            // Standard: Row1 = minutes, Row2 = hours, Row3 = days+weeks+months
            if (timeframeGroups.ContainsKey("Minutes") && timeframeGroups["Minutes"].Count > 0)
                AddTimeframeGroup(timeframeGroups["Minutes"]);
            if (timeframeGroups.ContainsKey("Hours") && timeframeGroups["Hours"].Count > 0)
                AddTimeframeGroup(timeframeGroups["Hours"]);

            var standardDwm = new List<TimeFrame>();
            foreach (var key in new[] { "Days", "Weeks", "Months" })
                if (timeframeGroups.ContainsKey(key)) standardDwm.AddRange(timeframeGroups[key]);
            if (standardDwm.Count > 0) AddTimeframeGroup(standardDwm);

            // Tick: 4 rows grouped by digit count (1-digit / 2-digit / 3-digit / 4-digit+)
            var tickAll = new List<TimeFrame>();
            foreach (var key in new[] { "Tick-Tick50", "Tick60-Tick1000" })
                if (timeframeGroups.ContainsKey(key)) tickAll.AddRange(timeframeGroups[key]);
            AddDigitGroupedRows(tickAll);

            // Renko: 4 rows grouped by digit count
            if (timeframeGroups.ContainsKey("Renko"))
                AddDigitGroupedRows(timeframeGroups["Renko"]);

            // Range: 4 rows grouped by digit count
            var rangeAll = new List<TimeFrame>();
            foreach (var key in new[] { "Range 1-80", "Range 100-10000" })
                if (timeframeGroups.ContainsKey(key)) rangeAll.AddRange(timeframeGroups[key]);
            AddDigitGroupedRows(rangeAll);

            // Heikin Ashi: Row1 = minutes, Row2 = hours, Row3 = days+weeks+months
            if (timeframeGroups.ContainsKey("HeikinMinutes") && timeframeGroups["HeikinMinutes"].Count > 0)
                AddTimeframeGroup(timeframeGroups["HeikinMinutes"]);
            if (timeframeGroups.ContainsKey("HeikinHours") && timeframeGroups["HeikinHours"].Count > 0)
                AddTimeframeGroup(timeframeGroups["HeikinHours"]);

            var haDwm = new List<TimeFrame>();
            foreach (var key in new[] { "HeikinDays", "HeikinWeeks", "HeikinMonths" })
                if (timeframeGroups.ContainsKey(key)) haDwm.AddRange(timeframeGroups[key]);
            if (haDwm.Count > 0) AddTimeframeGroup(haDwm);

            // Set initial button colors based on current timeframe
            UpdateButtonColors();
        }

        // Pins the rows to the same corner as the main panel, one row above/below it
        private void ApplyPosition()
        {
            if (_mainPanel == null) return;

            var position = _panel.Position;
            var zoomMargin = _panel.Margin;

            _mainPanel.HorizontalAlignment = (position == PanelPosition.TopLeft || position == PanelPosition.BottomLeft)
                ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            _mainPanel.VerticalAlignment = (position == PanelPosition.BottomLeft || position == PanelPosition.BottomRight)
                ? VerticalAlignment.Bottom : VerticalAlignment.Top;

            double tfTop = 0, tfBottom = 0;
            if (position == PanelPosition.BottomLeft || position == PanelPosition.BottomRight)
            {
                tfBottom = zoomMargin.Bottom + 21;
            }
            else
            {
                tfTop = zoomMargin.Top + 21;
            }

            _mainPanel.Margin = new Thickness(zoomMargin.Left, tfTop, zoomMargin.Right, tfBottom);

            bool isRight = position == PanelPosition.TopRight || position == PanelPosition.BottomRight;
            bool isBottom = position == PanelPosition.BottomLeft || position == PanelPosition.BottomRight;

            var orderedRows = isBottom ? _rowPanels.AsEnumerable().Reverse() : _rowPanels.AsEnumerable();
            foreach (var row in orderedRows)
            {
                row.HorizontalAlignment = isRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                _mainPanel.AddChild(row);
            }
        }

        public void UpdateButtonColors()
        {
            TimeFrame currentTimeframe = _chart.TimeFrame;

            foreach (var kvp in _timeframeButtonMap)
            {
                bool isActive = kvp.Key == currentTimeframe;
                kvp.Value.BackgroundColor = isActive ? _theme.ActiveButtonColor : _theme.ButtonColor;
                kvp.Value.ForegroundColor = isActive ? _theme.ActiveButtonTextColor : _theme.ButtonTextColor;
            }
        }

        private void AddTimeframeGroup(List<TimeFrame> timeframes)
        {
            var buttonsPanel = CreateButtonsPanel(timeframes);
            _rowPanels.Add(buttonsPanel);
        }

        private void AddDigitGroupedRows(List<TimeFrame> timeframes)
        {
            if (timeframes == null || timeframes.Count == 0) return;

            var buckets = new List<TimeFrame>[4];
            for (int i = 0; i < 4; i++) buckets[i] = new List<TimeFrame>();

            foreach (var tf in timeframes)
            {
                int num = ExtractDigits(tf);
                int idx = num < 10 ? 0 : num < 100 ? 1 : num < 1000 ? 2 : 3;
                buckets[idx].Add(tf);
            }

            foreach (var bucket in buckets)
                if (bucket.Count > 0) AddTimeframeGroup(bucket);
        }

        private static int ExtractDigits(TimeFrame tf)
        {
            string digits = new string(tf.ToString().Where(char.IsDigit).ToArray());
            return string.IsNullOrEmpty(digits) ? 0 : int.Parse(digits);
        }

        private StackPanel CreateButtonsPanel(List<TimeFrame> timeframes)
        {
            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = 0
            };

            foreach (var timeframe in timeframes)
            {
                // Get button text from the catalog
                string buttonText = _catalog.GetButtonText(timeframe);

                // Determine button width based on text length
                int buttonWidth = IsRangeTimeframe(timeframe) && buttonText.Length > 3
                    ? _wideButtonWidth
                    : _standardButtonWidth;

                var button = new Button
                {
                    Text = buttonText,
                    Width = buttonWidth,
                    Height = 20,
                    Margin = 1,
                    Padding = 0,
                    FontSize = 10,
                    BackgroundColor = _theme.ButtonColor,
                    ForegroundColor = _theme.ButtonTextColor,
                    CornerRadius = 1,
                };

                // Store the button associated with this timeframe
                _timeframeButtonMap[timeframe] = button;

                // Add click event handler with closure over the current timeframe
                button.Click += e =>
                {
                    _timeframe.Change(timeframe);
                    // Update colors after button click
                    UpdateButtonColors();
                };

                panel.AddChild(button);
            }

            return panel;
        }

        private bool IsRangeTimeframe(TimeFrame timeframe)
        {
            // Check if the timeframe is a range-based or renko-based timeframe
            string name = timeframe.ToString();
            return name.StartsWith("Range") || name.StartsWith("Renko");
        }
    }
}
