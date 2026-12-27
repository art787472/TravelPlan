using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;
using 旅遊景點規劃.Common;

namespace 旅遊景點規劃.Views.Pages.IntroductionPage
{
    [AddINotifyPropertyChangedInterface]
    public class IntroductionPageViewModel : INavigationAware
    {
        public string Introduction {  get; set; }

        public void LoadData(object data)
        {
            this.Introduction = data.ToString();
        }
    }
}
