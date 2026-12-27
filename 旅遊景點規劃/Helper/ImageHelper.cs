using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace 旅遊景點規劃.Helper
{
    public class ImageHelper
    {
        public static BitmapImage BitmapToBitmapImage(Bitmap bitmap)
        {
            var bitmapImage = new BitmapImage();
            using (var memory = new MemoryStream())
            {

                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                memory.Position = 0;

                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;  // 重要!讓它立即載入,才能釋放 stream
                bitmapImage.EndInit();
                bitmapImage.Freeze();  // 支援跨執行緒使用
            }

            return bitmapImage;
        }
    }
}
