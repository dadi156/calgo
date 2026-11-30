using System;
using cAlgo.API;

namespace cAlgo.Ct.RoundNumbers
{
    public class RoundNumbersRenderer
    {
        private readonly Chart _chart;
        private const string PREFIX = "DS_RoundLevel_";

        public RoundNumbersRenderer(Chart chart)
        {
            _chart = chart;
        }

        public void DrawRoundLevel(double level, double price, DateTime endTime, Color color, LineStyle lineStyle, string fontFamily, int fontSize)
        {
            string name = PREFIX + level;

            var line = _chart.DrawTrendLine(name, endTime.AddYears(-100), price, endTime, price, color, 1, lineStyle);
            if (line != null)
                line.IsInteractive = false;

            string labelName = PREFIX + "Label_" + level;
            string labelText = FormatPrice(price);

            var label = _chart.DrawText(labelName, labelText, endTime, price, color);
            if (label != null)
            {
                label.FontFamily = fontFamily;
                label.FontSize = fontSize;
                label.HorizontalAlignment = HorizontalAlignment.Right;
                label.VerticalAlignment = VerticalAlignment.Center;
            }
        }

        public void RemoveAll()
        {
            foreach (var obj in _chart.Objects)
            {
                if (obj.Name.StartsWith(PREFIX))
                    _chart.RemoveObject(obj.Name);
            }
        }

        private string FormatPrice(double price)
        {
            string fullPrice = price.ToString("F5", System.Globalization.CultureInfo.InvariantCulture);

            int decimalIndex = fullPrice.IndexOf('.');
            if (decimalIndex >= 0)
            {
                string decimals = fullPrice.Substring(decimalIndex + 1);

                int trailingZeros = 0;
                for (int i = decimals.Length - 1; i >= 0; i--)
                {
                    if (decimals[i] == '0') trailingZeros++;
                    else break;
                }

                if (trailingZeros >= 2)
                    return price.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            }

            return fullPrice;
        }
    }
}