using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using GoogleMapSDK.Contract.Models;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using 旅遊景點規劃.Helper;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.Command;
using PropertyChanged;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Views.Pages.OverviewPage;
using 旅遊景點規劃.Views.Pages.SavedListPage;
using 旅遊景點規劃.Views.Pages.RoutePlanningPage;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.PlaceDetailResponseModel;

namespace 旅遊景點規劃.Views.Pages.MapPage.PlaceSearchPage
{
    [AddINotifyPropertyChangedInterface]
    public class PlaceSearchViewModel
    {
        public string PlaceId { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Rating { get; set; }
        public string Website { get; set; }
        public bool IsOpenNow { get; set; }
        public string[] WeekdayText { get; set; }
        public BitmapImage PhotoReference { get; set; }
        public double UserValue { get; set; }
        public string Introduction { get; set; }
        public Review[] Reviews { get; set; }
        Place Place { get; set; }
        
        public INavigationService NavigationService { get; set; }
        public ICommand SearchFinishedCommand { get; set; }
        public ICommand TabSwitchCommand { get; set; }
        public ICommand SidebarNavCommand { get; set; }
        public PlaceSearchViewModel(INavigationService navigationService)
        {
            SearchFinishedCommand = new RelayCommand<Place>(SelectPlace);
            TabSwitchCommand = new RelayCommand<string>(TabSwitch);
            SidebarNavCommand = new RelayCommand<string>(SidebarNav);
            NavigationService = navigationService;
        }

        public void SelectPlace(Place place)
        {
            PlaceId = place.PlaceId;
            Title = place.Name;
            Address = place.Address;
            Rating = place.Rating.ToString();
            Phone = place.Phone;
            Website = place.Website;
            IsOpenNow = place.isOpenNow;
            WeekdayText = place.CurrentOpeningHours?.weekday_text;
            PhotoReference = ImageHelper.BitmapToBitmapImage(place.Photo_Reference);
            Introduction = place.EditorialSummary?.overview;
            Reviews = place.Reviews;
            Place = place;
            WeakReferenceMessenger.Default.Send<GoogleMapMarker>(new GoogleMapMarker { Place = place });

            // HW: 研究 WeakReference 能讓viewModel 或是任意檔案透過 weakReference 傳送給 MapPage 去控制地圖
            // 為選中的地點移動視角和添加marker
        }

        public void TabSwitch(string tabName)
        {
            switch (tabName)
            {
                case "TabOverview":
                    NavigationService.Navigate(typeof(OverviewPage.OverviewPage), Place);
                    break;
                case "TabReviews":
                    NavigationService.Navigate(typeof(CommentPage.CommentPage), Reviews);
                    break;
                case "TabAbout":
                    NavigationService.Navigate(typeof(IntroductionPage.IntroductionPage), Introduction);
                    break;
            }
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
            }
        }
    }
}
