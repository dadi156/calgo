using cAlgo.API;

namespace cAlgo.Ct.Ui
{
    public class ButtonTheme
    {
        public Color ButtonColor { get; set; }
        public Color ButtonTextColor { get; set; }
        public Color ActiveButtonColor { get; set; }
        public Color ActiveButtonTextColor { get; set; }
        public Color ChartToggleButtonColor { get; set; }
        public Color ChartToggleButtonTextColor { get; set; }

        public ButtonTheme()
        {
            ButtonColor = Color.FromHex("FF292929");
            ButtonTextColor = Color.FromHex("FFFFFFFF");
            ActiveButtonColor = Color.FromHex("FF393939");
            ActiveButtonTextColor = Color.FromHex("FFFFFFFF");
            ChartToggleButtonColor = Color.RoyalBlue;
            ChartToggleButtonTextColor = Color.FromHex("FFFFFFFF");
        }
    }
}