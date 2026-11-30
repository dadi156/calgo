using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.Zoom
{
    public sealed class ZoomUi : IUiContributor
    {
        private readonly ZoomComponent _zoom;
        private readonly UiFactory _factory;
        private readonly UiPanel _panel;
        private readonly List<Button> _levelButtons = new List<Button>();

        public ZoomUi(ZoomComponent zoom, UiFactory factory, UiPanel panel)
        {
            _zoom = zoom;
            _factory = factory;
            _panel = panel;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var group = _panel.CreateSectionPanel();

            // Order: -, +, then the preset levels
            var zoomOut = _factory.CreateButton("−", 20, 12);
            var zoomIn = _factory.CreateButton("+", 20, 12);
            zoomOut.Click += e => _zoom.ZoomOut();
            zoomIn.Click += e => _zoom.ZoomIn();
            group.AddChild(zoomOut);
            group.AddChild(zoomIn);

            List<int> zoomLevels = _zoom.State.ZoomLevels;
            if (zoomLevels != null && zoomLevels.Count > 0)
            {
                foreach (int level in zoomLevels)
                {
                    string buttonText = level.ToString();
                    var button = _factory.CreateButton(buttonText, buttonText.Length > 3 ? 38 : 30, 10);

                    button.Click += e =>
                    {
                        _zoom.SetZoomLevelFromPreset(level);
                        UpdateLevelButtonColors();
                    };

                    _levelButtons.Add(button);
                    group.AddChild(button);
                }

                _zoom.ZoomLevelChanged += OnZoomLevelChanged;
                UpdateLevelButtonColors();
            }

            var toggle = _factory.CreateToggleButton("🔍", 10);
            _panel.RegisterSection(UiSection.Zoom, group, toggle);

            return new List<UiItem> { new UiItem(UiOrder.ZoomToggle, toggle) };
        }

        private void OnZoomLevelChanged(int zoomLevel)
        {
            UpdateLevelButtonColors();
        }

        private void UpdateLevelButtonColors()
        {
            if (_levelButtons.Count == 0)
                return;

            var theme = _factory.Theme;
            string currentZoomText = _zoom.State.CurrentZoomLevel.ToString();
            foreach (var button in _levelButtons)
            {
                bool isActive = button.Text == currentZoomText;
                button.BackgroundColor = isActive ? theme.ActiveButtonColor : theme.ButtonColor;
                button.ForegroundColor = isActive ? theme.ActiveButtonTextColor : theme.ButtonTextColor;
            }
        }
    }
}