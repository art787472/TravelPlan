using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace 旅遊景點規劃.Common
{
    public interface INavigationService
    {
        void SetFrame(Frame frame);
        void Navigate(Type type, object data = null);
    }
}
