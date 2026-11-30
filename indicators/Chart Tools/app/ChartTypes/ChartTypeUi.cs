using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.ChartTypes
{
    public sealed class ChartTypeUi : IUiContributor
    {
        private readonly ChartTypeComponent _chartType;
        private readonly UiFactory _factory;
        private readonly UiPanel _panel;
        private readonly List<(Button button, ChartType chartType)> _buttons = new List<(Button, ChartType)>();

        public ChartTypeUi(ChartTypeComponent chartType, UiFactory factory, UiPanel panel)
        {
            _chartType = chartType;
            _factory = factory;
            _panel = panel;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var state = _chartType.State;
            var entries = new List<(string label, ChartType type, bool enabled)>
    {
        ("BR", ChartType.Bars,         state.ShowBars),
        ("CS", ChartType.Candlesticks, state.ShowCandlesticks),
        ("LN", ChartType.Line,         state.ShowLine),
        ("DT", ChartType.Dots,         state.ShowDots),
        ("AR", ChartType.Area,         state.ShowArea),
        ("HL", ChartType.Hlc,          state.ShowHlc),
    };

            var group = _panel.CreateSectionPanel();

            foreach (var (label, chartType, enabled) in entries)
            {
                if (!enabled) continue;

                var button = _factory.CreateButton(label, label.Length > 3 ? 32 : 28, 10);

                var capturedType = chartType;
                button.Click += e =>
                {
                    _chartType.SetChartType(capturedType);
                    UpdateButtonColors();
                };

                _buttons.Add((button, chartType));
                group.AddChild(button);
            }

            UpdateButtonColors();

            var items = new List<UiItem>();
            if (_buttons.Count > 0)
            {
                var toggle = _factory.CreateToggleButton("📈", 10);
                _panel.RegisterSection(UiSection.ChartType, group, toggle);
                items.Add(new UiItem(UiOrder.ChartTypeToggle, toggle));
            }
            return items;
        }

        private void UpdateButtonColors()
        {
            var theme = _factory.Theme;
            ChartType current = _chartType.Current;
            foreach (var (button, chartType) in _buttons)
            {
                bool isActive = chartType == current;
                button.BackgroundColor = isActive ? theme.ActiveButtonColor : theme.ButtonColor;
                button.ForegroundColor = isActive ? theme.ActiveButtonTextColor : theme.ButtonTextColor;
            }
        }
    }
}