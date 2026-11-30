using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.BidAsk;
using cAlgo.Ct.ChartScale;
using cAlgo.Ct.ChartTypes;
using cAlgo.Ct.Core;
using cAlgo.Ct.Favorite;
using cAlgo.Ct.PeriodSeparator;
using cAlgo.Ct.RoundNumbers;
using cAlgo.Ct.Settings;
using cAlgo.Ct.Spread;
using cAlgo.Ct.Timeframe;
using cAlgo.Ct.Ui;
using cAlgo.Ct.Zoom;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None, AutoRescale = true)]
    public class ChartTools : Indicator
    {
        #region Parameters

        #region Instance ID

        [Parameter("ID", DefaultValue = 1, MinValue = 0, Group = "Instance")]
        public int ChartToolsId { get; set; }

        #endregion

        #region TimeFrame Type

        [Parameter("Standard", DefaultValue = true, Group = "TimeFrame Type")]
        public bool ShowStandardTimeframes { get; set; }

        [Parameter("Tick", DefaultValue = true, Group = "TimeFrame Type")]
        public bool ShowTickTimeframes { get; set; }

        [Parameter("Renko", DefaultValue = false, Group = "TimeFrame Type")]
        public bool ShowRenkoTimeframes { get; set; }

        [Parameter("Range", DefaultValue = false, Group = "TimeFrame Type")]
        public bool ShowRangeTimeframes { get; set; }

        [Parameter("Heikin Ashi", DefaultValue = false, Group = "TimeFrame Type")]
        public bool ShowHeikinAshiTimeframes { get; set; }

        #endregion

        #region Chart Types

        [Parameter("Bars", DefaultValue = false, Group = "Chart Types")]
        public bool EnableBars { get; set; }

        [Parameter("Candlestick", DefaultValue = true, Group = "Chart Types")]
        public bool EnableCandlesticks { get; set; }

        [Parameter("Line", DefaultValue = false, Group = "Chart Types")]
        public bool EnableLine { get; set; }

        [Parameter("Dots", DefaultValue = false, Group = "Chart Types")]
        public bool EnableDots { get; set; }

        [Parameter("Area", DefaultValue = true, Group = "Chart Types")]
        public bool EnableArea { get; set; }

        [Parameter("HLC", DefaultValue = false, Group = "Chart Types")]
        public bool EnableHlc { get; set; }

        #endregion

        #region Favorite TimeFrame

        [Parameter("Buttons", DefaultValue = true, Group = "Favorite TimeFrame")]
        public bool EnableFavoriteTimeframes { get; set; }

        [Parameter("TimeFrames", DefaultValue = "m1, m5, m15, h1, h4, D1, W, MN", Group = "Favorite TimeFrame")]
        public string FavoriteTimeframes { get; set; }

        #endregion

        #region Zoom Levels

        [Parameter("Step Size", DefaultValue = 5, MinValue = 5, MaxValue = 100, Step = 5, Group = "Zoom Levels")]
        public int ZoomStep { get; set; }

        [Parameter("Levels", DefaultValue = "20, 35, 50, 75, 100, 150, 200", Group = "Zoom Levels")]
        public string ZoomLevels { get; set; }

        #endregion

        #region Grid

        [Parameter("Grid", DefaultValue = false, Group = "Grid")]
        public bool EnableRoundNumbers { get; set; }

        [Parameter("Step", DefaultValue = 25, MinValue = 5, Step = 5, Group = "Grid")]
        public int RoundMultiplier { get; set; }

        [Parameter("Line", DefaultValue = LineStyle.Solid, Group = "Grid")]
        public LineStyle RoundLineStyle { get; set; }

        [Parameter("Color", DefaultValue = "44B0C4DE", Group = "Grid")]
        public Color RoundLineColor { get; set; }

        #endregion

        #region Period Separator

        [Parameter("Enable", DefaultValue = false, Group = "Period Separators")]
        public bool EnablePeriodSeparators { get; set; }

        [Parameter("Period", DefaultValue = PeriodType.Auto, Group = "Period Separators")]
        public PeriodType PeriodType { get; set; }

        [Parameter("Count", DefaultValue = 6, MinValue = 1, MaxValue = 60, Group = "Period Separators")]
        public int SeparatorCount { get; set; }

        [Parameter("Line", DefaultValue = LineStyle.Solid, Group = "Period Separators")]
        public LineStyle SeparatorLineStyle { get; set; }

        [Parameter("Label", DefaultValue = false, Group = "Period Separators")]
        public bool ShowSeparatorLabel { get; set; }

        [Parameter("Color", DefaultValue = "44B0C4DE", Group = "Period Separators")]
        public Color SeparatorColor { get; set; }

        [Parameter("Dropdown", DefaultValue = false, Group = "Period Separators")]
        public bool ShowPeriodDropdown { get; set; }

        #endregion

        #region Bid-Ask Line

        [Parameter("Enable", DefaultValue = true, Group = "Bid-Ask Lines")]
        public bool EnableBidAskLines { get; set; }

        [Parameter("Ask Color", DefaultValue = "FF00843B", Group = "Bid-Ask Lines")]
        public Color AskLineColor { get; set; }

        [Parameter("Bid Color", DefaultValue = "FFF15923", Group = "Bid-Ask Lines")]
        public Color BidLineColor { get; set; }

        #endregion

        #region Spread

        [Parameter("Enable", DefaultValue = false, Group = "Spread")]
        public bool EnableSpread { get; set; }

        #endregion

        #region Chart Scale

        [Parameter("Top", DefaultValue = 10, MinValue = 0, Group = "Chart Scale")]
        public int TopScalePips { get; set; }

        [Parameter("Bottom", DefaultValue = 10, MinValue = 0, Group = "Chart Scale")]
        public int BottomScalePips { get; set; }

        [Parameter("Predefined Scales", DefaultValue = "0, 5, 10, 25, 50, 100, 250, 500, 1000, 2500, 5000, 10000, 25000, 50000, 100000, 250000, 500000, 1000000", Group = "Chart Scale")]
        public string PredefinedScales { get; set; }

        [Parameter("Dropdown", DefaultValue = true, Group = "Chart Scale")]
        public bool ShowChartScaleDropdown { get; set; }

        #endregion

        #region Buttons

        [Parameter("Position", DefaultValue = PanelPosition.BottomLeft, Group = "Buttons")]
        public PanelPosition PanelPosition { get; set; }

        [Parameter("Margin", DefaultValue = "0, 0, 0, 4", Group = "Buttons")]
        public string PanelMargin { get; set; }

        #endregion

        #region Button Colors

        [Parameter("Button", DefaultValue = "FF292929", Group = "Button Colors")]
        public Color ButtonColor { get; set; }

        [Parameter("Text", DefaultValue = "FFFFFFFF", Group = "Button Colors")]
        public Color ButtonTextColor { get; set; }

        [Parameter("Active Button", DefaultValue = "FFEF5350", Group = "Button Colors")]
        public Color ActiveButtonColor { get; set; }

        [Parameter("Active Text", DefaultValue = "FFFFFFFF", Group = "Button Colors")]
        public Color ActiveButtonTextColor { get; set; }

        [Parameter("Chart Toggle", DefaultValue = "FF26A69A", Group = "Button Colors")]
        public Color ChartToggleButtonColor { get; set; }

        [Parameter("Chart Toggle Text", DefaultValue = "FFFFFFFF", Group = "Button Colors")]
        public Color ChartToggleButtonTextColor { get; set; }

        #endregion

        #region Labels

        [Parameter("Font Family", DefaultValue = "Bahnschrift", Group = "Labels")]
        public string LabelFontFamily { get; set; }

        [Parameter("Font Size", DefaultValue = 10, MinValue = 6, MaxValue = 24, Group = "Labels")]
        public int LabelFontSize { get; set; }

        #endregion

        #endregion

        #region Outputs

        #region Chart Scale

        [Output("Top Scale", LineColor = "00FFFFFF", PlotType = PlotType.DiscontinuousLine)]
        public IndicatorDataSeries TopScaleLine { get; set; }

        [Output("Bottom Scale", LineColor = "00FFFFFF", PlotType = PlotType.DiscontinuousLine)]
        public IndicatorDataSeries BottomScaleLine { get; set; }

        #endregion

        #endregion

        #region Private Fields

        private IndicatorHost _host;
        private ComponentRegistry _components;
        private SettingsStore _settings;
        private UiFactory _uiFactory;
        private UiPanel _uiPanel;
        private UiState _uiState;

        private TimeframeComponent _timeframe;
        private BidAskComponent _bidAsk;
        private SpreadComponent _spread;
        private ChartTypeComponent _chartType;
        private ZoomComponent _zoom;
        private ChartScaleComponent _chartScale;
        private PeriodSeparatorComponent _periodSeparator;
        private RoundNumbersComponent _roundNumbers;

        #endregion

        #region Lifecycle

        protected override void Initialize()
        {
            _host = new IndicatorHost(Bars, Chart, MarketData, Symbol, ChartToolsId, () => IsLastBar);
            _components = new ComponentRegistry(message => Print(message));

            _uiFactory = new UiFactory(new ButtonTheme
            {
                ButtonColor = ButtonColor,
                ButtonTextColor = ButtonTextColor,
                ActiveButtonColor = ActiveButtonColor,
                ActiveButtonTextColor = ActiveButtonTextColor,
                ChartToggleButtonColor = ChartToggleButtonColor,
                ChartToggleButtonTextColor = ChartToggleButtonTextColor
            });

            // Timeframe buttons
            _timeframe = new TimeframeComponent(_host, new TimeframeCatalog(ShowStandardTimeframes,
                ShowTickTimeframes, ShowRenkoTimeframes, ShowRangeTimeframes, ShowHeikinAshiTimeframes));

            // Bid-Ask Lines
            _bidAsk = new BidAskComponent(_host, new BidAskState
            {
                IsEnabled = EnableBidAskLines,
                AskColor = AskLineColor,
                BidColor = BidLineColor
            });

            // Spread
            _spread = new SpreadComponent(_host, EnableSpread);

            // Chart Type
            var chartTypeState = new ChartTypeState
            {
                ShowBars = EnableBars,
                ShowCandlesticks = EnableCandlesticks,
                ShowLine = EnableLine,
                ShowDots = EnableDots,
                ShowArea = EnableArea,
                ShowHlc = EnableHlc
            };
            _chartType = new ChartTypeComponent(_host, chartTypeState);

            // Zoom
            var zoomState = new ZoomState { ZoomStep = ZoomStep };
            int[] parsedZoomLevels = NumberListParser.Parse(ZoomLevels);
            zoomState.ZoomLevels = parsedZoomLevels != null
                ? new List<int>(Array.ConvertAll(parsedZoomLevels,
                    v => ZoomComponent.NormalizeZoomLevel(v, zoomState.MinZoomLevel, zoomState.MaxZoomLevel)))
                : new List<int> { 20, 50, 75, 100, 150, 200 };
            _zoom = new ZoomComponent(_host, zoomState);

            // Chart Scale
            _chartScale = new ChartScaleComponent(_host, new ChartScaleState(TopScalePips, BottomScalePips),
                TopScaleLine, BottomScaleLine);

            // Period Separators
            var periodSeparatorState = new PeriodSeparatorState
            {
                IsEnabled = EnablePeriodSeparators,
                SelectedPeriodType = PeriodType,
                SeparatorCount = SeparatorCount,
                SeparatorColor = SeparatorColor,
                FontFamily = LabelFontFamily,
                FontSize = LabelFontSize,
                SeparatorLineStyle = SeparatorLineStyle,
                ShowLabel = ShowSeparatorLabel
            };
            _periodSeparator = new PeriodSeparatorComponent(_host, periodSeparatorState);

            // Round Numbers
            _roundNumbers = new RoundNumbersComponent(_host, new RoundNumbersRenderer(Chart),
                EnableRoundNumbers, RoundMultiplier, RoundLineColor, RoundLineStyle, LabelFontFamily, LabelFontSize);

            // A hidden dropdown cannot change its value, so the Properties dialog must win over the settings file
            int[] predefinedScales = ShowChartScaleDropdown ? NumberListParser.Parse(PredefinedScales) : null;
            bool scaleDropdownVisible = predefinedScales != null && predefinedScales.Length > 0;
            bool periodDropdownVisible = EnablePeriodSeparators && ShowPeriodDropdown;

            // Settings: registration order = line order in the file
            _uiState = new UiState();
            _settings = new SettingsStore(SymbolName, ChartToolsId);
            _settings.Add(new ChartScaleSettingsSection(_chartScale.State, TopScalePips, BottomScalePips,
                scaleDropdownVisible));
            _settings.Add(new PeriodSeparatorSettingsSection(periodSeparatorState, PeriodType, periodDropdownVisible));
            _settings.Add(new UiSettingsSection(_uiState));
            _settings.Load();

            // Registration order = Initialize/Calculate order; Dispose runs in reverse
            _components.Add(_timeframe);
            _components.Add(_periodSeparator);
            _components.Add(_bidAsk);
            _components.Add(_spread);
            _components.Add(_roundNumbers);
            _components.Add(_chartScale);
            _components.Add(_chartType);
            _components.Add(_zoom);
            _components.Initialize();

            // Panel
            _uiPanel = new UiPanel(Chart, _uiFactory, PanelPosition, PanelMargin, _uiState, SaveSettings);
            _uiPanel.Add(new SpreadUi(_spread, _uiFactory, EnableSpread));
            _uiPanel.Add(new ChartScaleUi(_chartScale, _uiFactory, predefinedScales, SaveSettings));
            _uiPanel.Add(new PeriodSeparatorUi(_periodSeparator, periodSeparatorState, _uiFactory,
                periodDropdownVisible, SaveSettings));
            _uiPanel.Add(new TimeframeUi(_host, _timeframe, _uiFactory, _uiPanel));
            _uiPanel.Add(new ChartTypeUi(_chartType, _uiFactory, _uiPanel));
            _uiPanel.Add(new FavoriteUi(_host, _timeframe, _uiFactory, _uiPanel,
                EnableFavoriteTimeframes, FavoriteTimeframes));
            _uiPanel.Add(new ZoomUi(_zoom, _uiFactory, _uiPanel));
            _uiPanel.Build();

            SaveSettings();
        }

        public override void Calculate(int index)
        {
            _components.Calculate(index);
        }

        protected override void OnDestroy()
        {
            _components?.Dispose();
        }

        #endregion

        #region Settings

        private void SaveSettings()
        {
            _settings?.Save();
        }

        #endregion
    }
}
