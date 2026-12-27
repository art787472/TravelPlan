using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using 旅遊景點規劃.Command;
using 旅遊景點規劃.Common;

namespace 旅遊景點規劃.Views.Pages.MapPage
{
    public class MapViewModel
    {
        public INavigationService NavigationService { get; set; }
        public ICommand SidebarNavCommand { get; set; }

        public MapViewModel(INavigationService navigationService)
        {
            NavigationService = navigationService;
            SidebarNavCommand = new RelayCommand<string>(SidebarNav);
            NavigationService = navigationService;
        }

        public void SidebarNav(string target)
        {
            switch (target)
            {
                case "SavedList":
                    NavigationService.Navigate(typeof(SavedListPage.SavedListPage));
                    break;
                case "RoutePlanning":
                    NavigationService.Navigate(typeof(RoutePlanningPage.RoutePlanningPage));
                    break;
                case "PlaceSearch":
                    NavigationService.Navigate(typeof(PlaceSearchPage.PlaceSearchPage));
                    break;
                case "SavedListDetail":
                    NavigationService.Navigate(typeof(SavedListDetailPage.SavedListDetailPage));
                    break;
            }
        }
    }
}
