using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Timeframe;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.Favorite
{
    public sealed class FavoriteUi : IUiContributor
    {
        private readonly Chart _chart;
        private readonly TimeframeComponent _timeframe;
        private readonly UiFactory _factory;
        private readonly UiPanel _panel;
        private readonly bool _enabled;
        private readonly string _favoriteTimeframes;
        private readonly List<Button> _buttons = new List<Button>();

        public FavoriteUi(IndicatorHost host, TimeframeComponent timeframe, UiFactory factory, UiPanel panel,
            bool enabled, string favoriteTimeframes)
        {
            _chart = host.Chart;
            _timeframe = timeframe;
            _factory = factory;
            _panel = panel;
            _enabled = enabled;
            _favoriteTimeframes = favoriteTimeframes;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var items = new List<UiItem>();
            if (!_enabled)
                return items;

            var group = _panel.CreateSectionPanel();

            if (!string.IsNullOrWhiteSpace(_favoriteTimeframes))
            {
                foreach (TimeFrame timeframe in TimeFrameExtensions.ParseFavoriteTimeframes(_favoriteTimeframes))
                {
                    string buttonText = timeframe.ToShortString();
                    var button = _factory.CreateButton(buttonText, buttonText.Length > 3 ? 38 : 30, 10);

                    // Closure over the current timeframe
                    button.Click += e =>
                    {
                        _timeframe.Change(timeframe);
                        UpdateButtonColors();
                    };

                    _buttons.Add(button);
                    group.AddChild(button);
                }
            }

            UpdateButtonColors();
            _timeframe.TimeFrameChanged += UpdateButtonColors;

            var toggle = _factory.CreateToggleButton("★", 14);
            _panel.RegisterSection(UiSection.Favorite, group, toggle);

            items.Add(new UiItem(UiOrder.FavoriteToggle, toggle));
            return items;
        }

        private void UpdateButtonColors()
        {
            if (_buttons.Count == 0)
                return;

            var theme = _factory.Theme;
            string currentText = _chart.TimeFrame.ToShortString();
            foreach (var button in _buttons)
            {
                bool isActive = button.Text.Equals(currentText, StringComparison.OrdinalIgnoreCase);
                button.BackgroundColor = isActive ? theme.ActiveButtonColor : theme.ButtonColor;
                button.ForegroundColor = isActive ? theme.ActiveButtonTextColor : theme.ButtonTextColor;
            }
        }
    }
}