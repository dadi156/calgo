using System.Collections.Generic;
using cAlgo.API;
using cAlgo.Ct.Core;
using cAlgo.Ct.Ui;

namespace cAlgo.Ct.Spread
{
    public sealed class SpreadUi : IUiContributor
    {
        private readonly SpreadComponent _spread;
        private readonly UiFactory _factory;
        private readonly bool _enabled;
        private Button _button;

        public SpreadUi(SpreadComponent spread, UiFactory factory, bool enabled)
        {
            _spread = spread;
            _factory = factory;
            _enabled = enabled;
        }

        public IEnumerable<UiItem> BuildControls()
        {
            var items = new List<UiItem>();
            if (!_enabled)
                return items;

            _button = _factory.CreateButton("-", 40, 10);
            _button.IsEnabled = false;
            _spread.SpreadUpdated += Update;

            items.Add(new UiItem(UiOrder.Spread, _button));
            return items;
        }

        private void Update(double spreadPips)
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            _button.Text = spreadPips >= 1000
                ? (spreadPips / 1000.0).ToString("F2", ci) + "k"
                : spreadPips.ToString("F1", ci);
        }
    }
}