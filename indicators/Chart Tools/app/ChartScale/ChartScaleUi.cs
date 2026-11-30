using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.ChartScale
{
    public sealed class ChartScaleUi : IUiContributor
    {
        private readonly ChartScaleComponent _scale;
        private readonly UiFactory _factory;
        private readonly int[] _predefined;
        private readonly Action _onChanged;

        // predefined: null/empty = no dropdown
        public ChartScaleUi(ChartScaleComponent scale, UiFactory factory, int[] predefined, Action onChanged)
        {
            _scale = scale;
            _factory = factory;
            _predefined = predefined;
            _onChanged = onChanged;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var items = new List<UiItem>();
            if (_predefined == null || _predefined.Length == 0)
                return items;

            var dropdown = _factory.CreateComboBox(60);
            dropdown.AddItem("—");
            foreach (int val in _predefined)
                dropdown.AddItem(val.ToString());

            int selectedIdx = 0;
            var state = _scale.State;
            if (state.Top == state.Bottom)
            {
                for (int i = 0; i < _predefined.Length; i++)
                {
                    if (_predefined[i] == state.Top)
                    {
                        selectedIdx = i + 1; // +1 because index 0 is "—"
                        break;
                    }
                }
            }
            dropdown.SelectedIndex = selectedIdx;
            dropdown.SelectedItemChanged += OnSelectedItemChanged;

            items.Add(new UiItem(UiOrder.ChartScale, dropdown));
            return items;
        }

        private void OnSelectedItemChanged(ComboBoxSelectedItemChangedEventArgs args)
        {
            if (args.SelectedItem == "—") return;
            if (int.TryParse(args.SelectedItem, out int value))
            {
                _scale.SetScale(value);
                _onChanged();
            }
        }
    }
}