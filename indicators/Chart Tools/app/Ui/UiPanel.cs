using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;

namespace cAlgo.Ct.Ui
{
    // Owns the chart control panel: collects contributors and orders their controls.
    public sealed class UiPanel
    {
        private readonly Chart _chart;
        private readonly UiFactory _factory;
        private readonly UiState _state;
        private readonly Action _onCollapsedChanged;
        private readonly List<IUiContributor> _contributors = new List<IUiContributor>();
        private readonly List<SectionEntry> _sections = new List<SectionEntry>();
        private StackPanel _panel;
        private StackPanel _itemsPanel;
        private Button _masterButton;

        public UiPanel(Chart chart, UiFactory factory, PanelPosition position, string margin,
            UiState state, Action onCollapsedChanged)
        {
            _chart = chart;
            _factory = factory;
            Position = position;
            Margin = UiFactory.ParseMargin(margin);
            _state = state;
            _onCollapsedChanged = onCollapsedChanged;
        }

        public PanelPosition Position { get; }
        public Thickness Margin { get; }

        public bool IsCollapsed => _state.Collapsed;

        // Raised when the panel collapses/expands (also once at Build); separate panels follow it
        public event Action CollapsedChanged;

        public bool IsLeft => Position == PanelPosition.TopLeft || Position == PanelPosition.BottomLeft;
        public bool IsBottom => Position == PanelPosition.BottomLeft || Position == PanelPosition.BottomRight;

        private sealed class SectionEntry
        {
            public UiSection Id;
            public StackPanel Content;
            public Button Toggle;
        }

        // One-row floating panel pinned to the same corner as the main panel, one row above/below it
        public StackPanel CreateSectionPanel()
        {
            // 22 = panel button height (20) + 2 px gap, same as the timeframe rows (their buttons have a 1 px vertical margin)
            double top = 0, bottom = 0;
            if (IsBottom)
                bottom = Margin.Bottom + 22;
            else
                top = Margin.Top + 22;

            return new StackPanel
            {
                HorizontalAlignment = IsLeft ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                VerticalAlignment = IsBottom ? VerticalAlignment.Bottom : VerticalAlignment.Top,
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(Margin.Left, top, Margin.Right, bottom),
                IsVisible = false
            };
        }

        // Registers a toggle button with its floating panel (accordion: one open section at a time)
        public void RegisterSection(UiSection id, StackPanel content, Button toggle)
        {
            _sections.Add(new SectionEntry { Id = id, Content = content, Toggle = toggle });
            toggle.Click += e => ToggleSection(id);
            _chart.AddControl(content);
        }

        private void ToggleSection(UiSection id)
        {
            _state.ActiveSection = _state.ActiveSection == id ? UiSection.None : id;
            RefreshSections();
            _onCollapsedChanged(); // saves the settings
        }

        private void RefreshSections()
        {
            var theme = _factory.Theme;
            foreach (var section in _sections)
            {
                bool active = _state.ActiveSection == section.Id;
                section.Content.IsVisible = active && !_state.Collapsed;
                section.Toggle.BackgroundColor = active ? theme.ActiveButtonColor : theme.ChartToggleButtonColor;
                section.Toggle.ForegroundColor = active ? theme.ActiveButtonTextColor : theme.ChartToggleButtonTextColor;
            }
        }

        public void Add(IUiContributor contributor)
        {
            _contributors.Add(contributor);
        }

        public void Build()
        {
            if (_panel != null)
                return;

            var items = new List<UiItem>();
            for (int i = 0; i < _contributors.Count; i++)
                items.AddRange(_contributors[i].BuildControls());
            items.Sort((a, b) => a.Order.CompareTo(b.Order));

            _panel = new StackPanel
            {
                HorizontalAlignment = IsLeft ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                VerticalAlignment = IsBottom ? VerticalAlignment.Bottom : VerticalAlignment.Top,
                Orientation = Orientation.Horizontal,
                Margin = Margin
            };

            // Item controls live in their own panel so the master button can hide them
            _itemsPanel = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var item in items)
                _itemsPanel.AddChild(item.Control);
            _panel.AddChild(_itemsPanel);

            // Master button: always last, whatever the panel position
            _masterButton = _factory.CreateButton("✕", 20, 12);
            _masterButton.Click += e => ToggleCollapsed();
            _panel.AddChild(_masterButton);

            ApplyCollapsed();
            _chart.AddControl(_panel);
        }

        private void ToggleCollapsed()
        {
            _state.Collapsed = !_state.Collapsed;
            ApplyCollapsed();
            _onCollapsedChanged();
        }

        // Collapsed: only the master button stays visible
        private void ApplyCollapsed()
        {
            _itemsPanel.IsVisible = !_state.Collapsed;
            _masterButton.Text = _state.Collapsed ? "☰" : "✕";
            RefreshSections();
            CollapsedChanged?.Invoke();
        }
    }
}