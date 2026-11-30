using System;
using cAlgo.Ct.Settings;

namespace cAlgo.Ct.Ui
{
    // Accordion: only one section's items are shown at a time
    public enum UiSection
    {
        None,
        Timeframe,
        ChartType,
        Favorite,
        Zoom
    }

    // Panel state that is not an indicator parameter (collapsed = only the master button is visible).
    public sealed class UiState
    {
        public bool Collapsed { get; set; }
        public UiSection ActiveSection { get; set; }
    }

    public sealed class UiSettingsSection : ISettingsSection
    {
        private readonly UiState _state;

        public UiSettingsSection(UiState state)
        {
            _state = state;
        }

        public void Save(SettingsWriter writer)
        {
            writer.Write("UiCollapsed", _state.Collapsed ? "1" : "0");
            writer.Write("ActiveSection", _state.ActiveSection.ToString());
        }

        public void Load(SettingsReader reader)
        {
            if (reader.TryGetLive("UiCollapsed", out string value) && (value == "0" || value == "1"))
                _state.Collapsed = value == "1";

            if (reader.TryGetLive("ActiveSection", out string section)
                && Enum.TryParse(section, out UiSection parsed)
                && Enum.IsDefined(typeof(UiSection), parsed))
            {
                _state.ActiveSection = parsed;
            }
        }
    }
}