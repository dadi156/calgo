using cAlgo.API;

namespace cAlgo.Ct.Ui
{
    // Creates the panel controls with the same look as before (size, padding, corner radius, theme colors).
    public sealed class UiFactory
    {
        public UiFactory(ButtonTheme theme)
        {
            Theme = theme ?? new ButtonTheme();
        }

        public ButtonTheme Theme { get; }

        // Regular panel button (timeframe, zoom level, chart type, spread)
        public Button CreateButton(string text, int width, int fontSize)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 20,
                Padding = 0,
                FontSize = fontSize,
                BackgroundColor = Theme.ButtonColor,
                ForegroundColor = Theme.ButtonTextColor,
                CornerRadius = 1,
                Margin = new Thickness(1, 0, 1, 0)
            };
        }

        // 20 x 20 toggle button (🕒 📈 ★ 🔍)
        public Button CreateToggleButton(string text, int fontSize)
        {
            return new Button
            {
                Text = text,
                Width = 20,
                Height = 20,
                Padding = 0,
                FontSize = fontSize,
                BackgroundColor = Theme.ChartToggleButtonColor,
                ForegroundColor = Theme.ChartToggleButtonTextColor,
                CornerRadius = 1,
                Margin = new Thickness(1, 0, 1, 0)
            };
        }

        public ComboBox CreateComboBox(int width)
        {
            return new ComboBox
            {
                Width = width,
                Height = 20,
                FontSize = 10,
                BackgroundColor = Theme.ButtonColor,
                ForegroundColor = Theme.ButtonTextColor,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(1, 0, 1, 0)
            };
        }

        public static Thickness ParseMargin(string marginStr)
        {
            try
            {
                var parts = marginStr.Split(',');
                if (parts.Length == 4)
                {
                    double left = double.Parse(parts[0].Trim());
                    double top = double.Parse(parts[1].Trim());
                    double right = double.Parse(parts[2].Trim());
                    double bottom = double.Parse(parts[3].Trim());
                    return new Thickness(left, top, right, bottom);
                }
            }
            catch { }
            return new Thickness(0, 6, 21, 0);
        }
    }
}