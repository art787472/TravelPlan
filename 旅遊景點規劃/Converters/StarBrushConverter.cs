using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace 旅遊景點規劃.Converters
{
    /// <summary>
    /// Rating (int / float / string) → 該顆星的顏色。ConverterParameter 傳 "1"~"5" 代表這顆星在第幾位。
    /// rating(四捨五入為整數) >= threshold → AccentBrush(金),否則 → DividerBrush(灰)。
    /// </summary>
    public class StarBrushConverter : IValueConverter
    {
        private static readonly SolidColorBrush Filled = Freeze(new SolidColorBrush(Color.FromRgb(0xFB, 0xBF, 0x24)));
        private static readonly SolidColorBrush Empty  = Freeze(new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55)));

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double raw = 0;
            if (value != null)
            {
                if (value is IConvertible)
                {
                    try { raw = System.Convert.ToDouble(value, CultureInfo.InvariantCulture); }
                    catch { raw = 0; }
                }
                else
                {
                    double.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out raw);
                }
            }
            int rating = (int)Math.Round(raw, MidpointRounding.AwayFromZero);
            int threshold = parameter == null ? 1 : int.Parse(parameter.ToString(), CultureInfo.InvariantCulture);
            return rating >= threshold ? Filled : Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;

        private static SolidColorBrush Freeze(SolidColorBrush b) { b.Freeze(); return b; }
    }
}
