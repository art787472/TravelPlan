using System.Windows.Controls;

namespace 旅遊景點規劃.Views.Pages.RoutePlanningPage
{
    public partial class RoutePlanningPage : Page
    {
        public RoutePlanningPage(RoutePlanningPageViewModel model)
        {
            InitializeComponent();
            this.DataContext = model;
        }


    }
}
