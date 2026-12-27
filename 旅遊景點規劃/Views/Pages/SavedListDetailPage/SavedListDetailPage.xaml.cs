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
using 旅遊景點規劃.Views.Pages.SavedListPage;

namespace 旅遊景點規劃.Views.Pages.SavedListDetailPage
{
    /// <summary>
    /// SavedListDetailPage.xaml 的互動邏輯
    /// </summary>
    public partial class SavedListDetailPage : Page
    {
        public SavedListDetailPage(SavedListDetailPageViewModel savedListDetailPageViewModel)
        {
            InitializeComponent();
            this.DataContext = savedListDetailPageViewModel;
        }
    }
}
