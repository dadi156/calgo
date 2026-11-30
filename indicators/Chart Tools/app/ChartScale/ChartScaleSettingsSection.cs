using cAlgo.Ct.Settings;

namespace cAlgo.Ct.ChartScale
{
    public sealed class ChartScaleSettingsSection : ISettingsSection
    {
        private readonly ChartScaleState _state;
        private readonly int _initTop;
        private readonly int _initBottom;
        private readonly bool _dropdownVisible;

        // initTop/initBottom: the Properties dialog values before the settings file is applied
        // dropdownVisible: without the dropdown nothing can change the value at runtime, so the dialog always wins
        public ChartScaleSettingsSection(ChartScaleState state, int initTop, int initBottom, bool dropdownVisible)
        {
            _state = state;
            _initTop = initTop;
            _initBottom = initBottom;
            _dropdownVisible = dropdownVisible;
        }

        public void Save(SettingsWriter writer)
        {
            if (_state.Top == _state.Bottom)
                writer.Write("Scale", _state.Top.ToString(), $"{_initTop},{_initBottom}");
        }

        public void Load(SettingsReader reader)
        {
            if (!_dropdownVisible)
                return;

            if (reader.TryGetLive("Scale", out string value) && int.TryParse(value, out int scale) && scale >= 0
                && !reader.IsDialogEdit("Scale", $"{_initTop},{_initBottom}", _initTop == 10 && _initBottom == 10))
            {
                _state.Top = scale;
                _state.Bottom = scale;
            }
        }
    }
}