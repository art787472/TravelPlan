using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CommunityToolkit.Mvvm.Messaging;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using GoogleMapSDK.Contract.API;
using GoogleMapSDK.Contract.API.Models.ResponseModels;
using GoogleMapSDK.Contract.Models;
using GoogleMapSDK.UI.WPF.Components.AutoCompleteTextBox.Base;
using GoogleMapSDK.UI.WPF.Components.AutoCompleteTextBox.PlaceAutoComplete;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Helper;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.ViewModel;
using static GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract;
using static GoogleMapSDK.Contract.ComponentContract.GoogleMapContract;
using PlaceSearchPage = 旅遊景點規劃.Views.Pages.MapPage.PlaceSearchPage.PlaceSearchPage;

namespace 旅遊景點規劃.Views.Pages.MapPage
{
    /// <summary>
    /// MapPage.xaml 的互動邏輯
    /// </summary>
    public partial class MapPage
    {
        private IGoogleMapContext _mapContext;
        private IGoogleMap gmap;
        private List<Place> mapMarkedPlaces = new List<Place>();
        public MapPage(IGoogleMap gmap,  INavigationService navigationService, IGoogleMapContext mapContext = null)
        {
            InitializeComponent();
            
            navigationService.SetFrame(frame);
            this.gmap = gmap;
            var mapViewModel = new MapViewModel(navigationService);
            DataContext = mapViewModel;
            _mapContext = mapContext;

            Grid.SetColumn((UserControl)gmap, 3);
            container.Children.Add((UserControl)gmap);

            Place TaipeiStation = new Place() { Location = new Location(25.0475613, 121.5173399) };
            Place Taipei101 = new Place() { Location = new Location(25.0339, 121.5650) };
            gmap.MovePosition(25.0475613, 121.5173399);
            gmap.AddMarker(TaipeiStation);

            WeakReferenceMessenger.Default.Register<ClearGoogleMarker>(this, (x, m) => 
            {
                foreach(var place in  mapMarkedPlaces)
                {

                    this.gmap.RemoveMarker(place);
                }
                mapMarkedPlaces.Clear();
            });
           
            WeakReferenceMessenger.Default.Register<GoogleMapMarker>(this,(x, m) => 
            {
                var place = m.Place;
                mapMarkedPlaces.Add(place);
                this.gmap.AddMarker(place);
                this.gmap.MovePosition(place.Location);

            });
            WeakReferenceMessenger.Default.Register<FrameModel>(this, (x, m) =>
            {
                switch (m.Name)
                {

                    case "RoutePlanning":
                        mapViewModel.NavigationService.Navigate(typeof(RoutePlanningPage.RoutePlanningPage));
                        break;
                    case "SavedList":
                        mapViewModel.NavigationService.Navigate(typeof(SavedListPage.SavedListPage));
                        break;
                    case "SavedListDetail":
                        mapViewModel.NavigationService.Navigate(typeof(SavedListDetailPage.SavedListDetailPage), m.Data);
                        break;
                }

            });

            WeakReferenceMessenger.Default.Register<RoutePlanningModel>(this, (x, m) =>
            {
                MapRoute route = new MapRoute(m.Places.Select(p => new PointLatLng(p.Location.Lat, p.Location.Lng)),"route");
                this.gmap.RemoveRoutes(route);
                this.gmap.AddRoutes(m.Places);
            
            });


            frame.Navigate(new PlaceSearchPage.PlaceSearchPage());
        }

        private bool _infoCollapsed = false;
        private void ToggleInfoBtn_Click(object sender, RoutedEventArgs e)
        {
            _infoCollapsed = !_infoCollapsed;
            InfoColumn.Width = _infoCollapsed ? new GridLength(0) : new GridLength(460);
            ToggleInfoIcon.Text = _infoCollapsed ? "▶" : "◀";
        }

        //public void PlaceSelected(object sender, Place place)
        //{
        //    Console.WriteLine(place.Name);
        //    this.gmap.MovePosition(place.Location);
        //    this.gmap.AddMarker(place);
        //}

        
    }
}
