using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 旅遊景點規劃.Model
{
    public class FrameModel
    {
        public string Name { get; set; }

        // 導覽時要帶給目標頁面的資料(會傳給 INavigationAware.LoadData)
        public object Data { get; set; }
    }
}
