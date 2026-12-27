using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.Messaging;
using GoogleMapSDK.Contract.Models;
using PropertyChanged;
using Wpf.Ui.Abstractions.Controls;
using 旅遊景點規劃.Command;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Helper;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.Views.Pages.MapPage.PlaceSearchPage;
using INavigationAware = 旅遊景點規劃.Common.INavigationAware;

namespace 旅遊景點規劃.Views.Pages.OverviewPage
{
    [AddINotifyPropertyChangedInterface]
    public class OverViewPageViewModel : INavigationAware
    {
        INavigationService NavigationService { get; set; }
        public ICommand SidebarNavCommand { get; set; }

        public OverViewPageViewModel(INavigationService navigationService)
        {
            NavigationService = navigationService;
            SidebarNavCommand = new RelayCommand<string>(SidebarNav);
        }

        public string Title { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Rating { get; set; }
        public string Website { get; set; }
        public bool IsOpenNow { get; set; }
        public string[] WeekdayText { get; set; }
        public BitmapImage PhotoReference { get; set; }




        public void LoadData(object data)
        {
            var place = (Place)data;
            Title = place.Name;
            Address = place.Address;
            Rating = place.Rating.ToString();
            Phone = place.Phone;
            Website = place.Website;
            IsOpenNow = place.isOpenNow;
            WeekdayText = place.CurrentOpeningHours?.weekday_text;
            PhotoReference = ImageHelper.BitmapToBitmapImage(place.Photo_Reference);
        }

        public void SidebarNav(string target)
        {
            WeakReferenceMessenger.Default.Send<FrameModel>(new FrameModel { Name = target });
            //switch (target)
            //{
            //    case "SavedList":
            //        WeakReferenceMessenger.Default.Send<FrameModel>(new FrameModel { Name = target });
            //        break;
            //    case "RoutePlanning":
            //        NavigationService.Navigate(typeof(RoutePlanningPage.RoutePlanningPage));
            //        break;
            //}
        }
    }
}
