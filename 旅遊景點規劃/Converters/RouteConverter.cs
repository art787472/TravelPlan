using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace 旅遊景點規劃.Converters
{
    /// <summary>
    /// 將 Google Directions API 的 maneuver 字串（turn-left、roundabout-right…）
    /// 轉換成 WPF-UI 的 SymbolRegular 列舉。
    /// maneuver 在部分路段可能為 null，此時回傳預設的直行箭頭。
    /// </summary>
    public class ManeuverToSymbolConverter : IValueConverter
    {
        public SymbolRegular Default { get; set; } = SymbolRegular.ArrowUp24;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var maneuver = (value as string)?.Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(maneuver))
                return Default;

            // 先處理完全比對的特例，再用關鍵字歸類左／右轉。
            switch (maneuver)
            {
                case "depart":
                    return SymbolRegular.Location24;

                case "arrive":
                    return SymbolRegular.Flag24;

                case "straight":
                case "merge":
                    return SymbolRegular.ArrowUp24;

                case "ferry":
                case "ferry-train":
                    return SymbolRegular.VehicleShip24;
            }

            if (maneuver.StartsWith("roundabout"))
                return SymbolRegular.ArrowClockwise24;

            

            if (maneuver.Contains("right"))
                return SymbolRegular.ArrowRight24;

            if (maneuver.Contains("left"))
                return SymbolRegular.ArrowLeft24;

            return Default;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Google Directions 的 html_instructions 內含 &lt;b&gt;、&lt;div&gt;、&lt;wbr/&gt; 等標籤，
    /// TextBlock 會原樣輸出。此轉換器剝除標籤並還原 HTML 實體。
    /// &lt;/div&gt; 與 &lt;br&gt; 會被換成空白，避免兩段文字黏在一起。
    /// </summary>
    public class HtmlToPlainTextConverter : IValueConverter
    {
        private static readonly Regex BreakTags =
            new Regex(@"</div>|<br\s*/?>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex AnyTag =
            new Regex(@"<[^>]+>", RegexOptions.Compiled);

        private static readonly Regex ExtraSpace =
            new Regex(@"\s{2,}", RegexOptions.Compiled);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var html = value as string;
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            var text = BreakTags.Replace(html, " ");
            text = AnyTag.Replace(text, string.Empty);
            text = WebUtility.HtmlDecode(text);
            text = ExtraSpace.Replace(text, " ");

            return text.Trim();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}