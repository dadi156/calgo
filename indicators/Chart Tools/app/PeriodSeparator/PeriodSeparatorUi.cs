using System;
using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.PeriodSeparator
{
    public sealed class PeriodSeparatorUi : IUiContributor
    {
        private readonly PeriodSeparatorComponent _separators;
        private readonly PeriodSeparatorState _state;
        private readonly UiFactory _factory;
        private readonly bool _enabled;
        private readonly Action _onChanged;

        public PeriodSeparatorUi(PeriodSeparatorComponent separators, PeriodSeparatorState state, UiFactory factory,
            bool enabled, Action onChanged)
        {
            _separators = separators;
            _state = state;
            _factory = factory;
            _enabled = enabled;
            _onChanged = onChanged;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var items = new List<UiItem>();
            if (!_enabled)
                return items;

            var dropdown = _factory.CreateComboBox(60);
            Array periodTypes = Enum.GetValues(typeof(PeriodType));
            foreach (PeriodType type in periodTypes)
                dropdown.AddItem(type.ToString());
            dropdown.SelectedIndex = Array.IndexOf(periodTypes, _state.SelectedPeriodType);
            dropdown.SelectedItemChanged += OnSelectedItemChanged;

            items.Add(new UiItem(UiOrder.PeriodType, dropdown));
            return items;
        }

        private void OnSelectedItemChanged(ComboBoxSelectedItemChangedEventArgs args)
        {
            if (Enum.TryParse(args.SelectedItem, out PeriodType value))
            {
                _separators.SetPeriodType(value);
                _onChanged();
            }
        }
    }
}