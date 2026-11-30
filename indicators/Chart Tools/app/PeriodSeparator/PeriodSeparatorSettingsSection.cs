using System;
using cAlgo.Ct.Settings;

namespace cAlgo.Ct.PeriodSeparator
{
    public sealed class PeriodSeparatorSettingsSection : ISettingsSection
    {
        private readonly PeriodSeparatorState _state;
        private readonly PeriodType _init;
        private readonly bool _dropdownVisible;

        // init: the Properties dialog value before the settings file is applied
        // dropdownVisible: without the dropdown nothing can change the value at runtime, so the dialog always wins
        public PeriodSeparatorSettingsSection(PeriodSeparatorState state, PeriodType init, bool dropdownVisible)
        {
            _state = state;
            _init = init;
            _dropdownVisible = dropdownVisible;
        }

        public void Save(SettingsWriter writer)
        {
            writer.Write("PeriodType", _state.SelectedPeriodType.ToString(), _init.ToString());
        }

        public void Load(SettingsReader reader)
        {
            if (!_dropdownVisible)
                return;

            if (reader.TryGetLive("PeriodType", out string value) && Enum.TryParse(value, out PeriodType type)
                && Enum.IsDefined(typeof(PeriodType), type)
                && !reader.IsDialogEdit("PeriodType", _init.ToString(), _init == PeriodType.Auto))
            {
                _state.SelectedPeriodType = type;
            }
        }
    }
}