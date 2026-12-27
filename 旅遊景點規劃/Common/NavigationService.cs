using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Wpf.Ui.Abstractions.Controls;

namespace 旅遊景點規劃.Common
{
    public class NavigationService : INavigationService
    {
        Frame frame;
        Dictionary<Type, Page> pages = new Dictionary<Type, Page>();
        public void Navigate(Type type, object data = null)
        {
            if (!pages.TryGetValue(type, out Page page))
            {
                var p  = App.serviceProvider.GetService(type);
                if (p != null)
                {
                    page = (Page)p;
                    pages[type] = page;
                    return;
                }
                page = (Page)Activator.CreateInstance(type);
                pages[type] = page;
            }
            if (data != null && page?.DataContext is INavigationAware navigationAware)
            {
                navigationAware.LoadData(data);
            }
            frame.Navigate(page);
        }

        public void SetFrame(Frame frame)
        {
            this.frame = frame;
        }
    }
}
