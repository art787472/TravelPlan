using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using 旅遊景點規劃.Common;
using NavigationService = 旅遊景點規劃.Common.NavigationService;

namespace 旅遊景點規劃.Views.Pages.MapPage.PlaceSearchPage
{
    /// <summary>
    /// PlaceSearchPage.xaml 的互動邏輯
    /// </summary>
    public partial class PlaceSearchPage : Page
    {
        public PlaceSearchPage()
        {
            InitializeComponent();
            INavigationService navigationService = new NavigationService();
            navigationService.SetFrame(tabframe);

            this.DataContext = new PlaceSearchViewModel(navigationService);
        }

        
    }
}
