using System.Linq;
using System.Text;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Messaging;
using GMap.NET;
using GoogleMapSDK.API.Context;
using GoogleMapSDK.API.Utility;
using GoogleMapSDK.Contract.API;
using GoogleMapSDK.Contract.API.Models.ResponseModels;
using GoogleMapSDK.Contract.Models;
using PropertyChanged;
using Wpf.Ui.Controls;
using 旅遊景點規劃.Command;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Model;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.RoutesResponseModel;

namespace 旅遊景點規劃.Views.Pages.RoutePlanningPage
{
    [AddINotifyPropertyChangedInterface]
    public class RoutePlanningPageViewModel : INavigationAware
    {
        private Place Start { get; set; }
        private Place Target { get; set; }
        private string travelMode { get; set; } = "DRIVE";

        private RoutesResponseModel.Step[] Steps { get; set; }
        public Navigationinstruction[] Navigationinstructions { get; set; }
        public RouteInstructions[] Instructions { get; set; }
        public string Time {  get; set; }
        public string Distance { get; set; }
        private IGoogleMapContext _googleMapContext { get; set; }

        public ICommand SearchStartFinishedCommand { get; set; }
        public ICommand SearchTargetFinishedCommand { get; set; }
        public ICommand RoutePlanningCommand { get; set; }

        public ICommand TravelModeCommand { get; set; }

        public RoutePlanningPageViewModel(IGoogleMapContext googleMapContext)
        {
            SearchStartFinishedCommand = new RelayCommand<Place>(SelectStart);
            SearchTargetFinishedCommand = new RelayCommand<Place>(SelectTarget);
            RoutePlanningCommand = new RelayCommand(RoutePlanning);
            TravelModeCommand = new RelayCommand<string>(SelectTravelMode);
            _googleMapContext = googleMapContext;
        }
        public void LoadData(object data)
        {
        }

        public void SelectStart(Place place)
        {
            Start = place;
        }


        public void SelectTarget(Place place)
        {
            Target = place;
        }

        public void SelectTravelMode(string travelMode)
        {
            this.travelMode = travelMode;
            if (this.Start == null || this.Target == null)
            {
                return;
            }
            //RoutePlanning();
        }

        public async void RoutePlanning()
        {
            var StartLatLng = new LatLng(Start.Location.Lat, Start.Location.Lng);
            var TargetLatLng = new LatLng(Target.Location.Lat, Target.Location.Lng);
            var StartLocation = new GoogleMapSDK.Contract.API.Models.RequestModels.RoutesRequestModel.Location(StartLatLng);
            var TargetLocation = new GoogleMapSDK.Contract.API.Models.RequestModels.RoutesRequestModel.Location(TargetLatLng);
            var res = await _googleMapContext.routesAPI.RoutesAsync(new GoogleMapSDK.Contract.API.Models.RequestModels.RoutesRequestModel
            {
                origin = new GoogleMapSDK.Contract.API.Models.RequestModels.RoutesRequestModel.Origin { location = StartLocation }
            ,
                destination = new GoogleMapSDK.Contract.API.Models.RequestModels.RoutesRequestModel.Destination { location = TargetLocation },
                travelMode = this.travelMode,
                // Routes API 只允許 DRIVE / TWO_WHEELER 帶 routingPreference,其他模式帶了會回 400
                routingPreference = (this.travelMode == "DRIVE" || this.travelMode == "TWO_WHEELER") ? "TRAFFIC_AWARE" : null

            });
           
            var Steps = res.routes[0].legs[0].steps;
            Time = TimeConverter(res.routes[0].legs[0].duration);
            Distance = DistanceConverter(res.routes[0].legs[0].distanceMeters);
            Instructions = res.routes[0].legs[0].steps.Select(x => new RouteInstructions { instructions = x.navigationInstruction.instructions, maneuver = x.navigationInstruction.maneuver, distance = $"{x.distanceMeters} 公尺" }).ToArray();
            
            var places = PolylineDecoder.Decode(res.routes[0].polyline.encodedPolyline);
            
            
            WeakReferenceMessenger.Default.Send<RoutePlanningModel>(new RoutePlanningModel { Places = places.Select(x => {
                return new Place() { Location = new Location(x.latitude, x.longitude) };
            }).ToList()
            });
        }



        private string DistanceConverter(int distance)
        {
            var km = 0;
            var meter = 0;
            km = distance / 1000;
            meter = distance % 1000;

            var sb = new StringBuilder();
            if (km > 0)
            {
                sb.Append($"{km} 公里 ");
            }
            sb.Append($"{meter} 公尺");

            return sb.ToString();
        }

        private string TimeConverter(string time)
        {
            if(!int.TryParse(time.Trim('s'), out int timevalue)) return "";

            var hour = 0;
            var minute = 0;
            var second = 0;

            minute = timevalue / 60;
            second = timevalue % 60;
            hour = minute / 60;
            minute = minute % 60;
            var sb = new StringBuilder();
            if (hour > 0)
            {
                sb.Append($"{hour}小時 ");
            }
            if(minute > 0)
            {
                sb.Append($"{minute}分鐘 ");
            }

            sb.Append($"{second} 秒");

            return sb.ToString();

        }
    }
    }
