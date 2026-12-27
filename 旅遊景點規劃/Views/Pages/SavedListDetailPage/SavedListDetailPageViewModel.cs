using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Messaging;
using GoogleMapSDK.API.Context;
using GoogleMapSDK.Contract.API;
using GoogleMapSDK.Contract.Models;
using PropertyChanged;
using 旅遊景點規劃.Command;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Entities;
using 旅遊景點規劃.Helper;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.Model.Dto;
using 旅遊景點規劃.Repository;
using 旅遊景點規劃.Views.Pages.SavedListPage;
using static GMap.NET.Entity.OpenStreetMapGeocodeEntity;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.PlaceDetailResponseModel;
using Location = GoogleMapSDK.Contract.Models.Location;
using Place = GoogleMapSDK.Contract.Models.Place;

namespace 旅遊景點規劃.Views.Pages.SavedListDetailPage
{
    [AddINotifyPropertyChangedInterface]
    public class SavedListDetailPageViewModel : INavigationAware
    {
        // 目前顯示的清單(由 SavedListPage 點擊時帶入)
        public SavedListItem SelectedList { get; set; }
        private IGoogleMapContext _googleMapContext { get; set; }

        private static SavedListRepository savedListRepository = new SavedListRepository();
        private Place Place { get; set; }

        public ICommand BackCommand { get; set; }
        public ICommand SearchFinishedCommand { get; set; }
        public ICommand AddPlaceCommand { get; set; }
        public ICommand ClickSavedListCommand { get; set; }
        public ICommand DeletePlaceCommmand {  get; set; }

        public SavedListDetailPageViewModel(IGoogleMapContext googleMapContext)
        {
            BackCommand = new Command.RelayCommand(() =>
                WeakReferenceMessenger.Default.Send<FrameModel>(new FrameModel { Name = "SavedList" }));
            _googleMapContext = googleMapContext;
            SearchFinishedCommand = new RelayCommand<GoogleMapSDK.Contract.Models.Place>(SelectPlace);
            AddPlaceCommand = new RelayCommand(async () =>
            {
                // 尚未從搜尋框選取地點
                if (Place == null) return;

                savedListRepository.CreateSavedListMap(Place.PlaceId, SelectedList.Id);
                var places = await GetPlaceList();
                SelectedList.Places = new ObservableCollection<SavedPlaceItem>(places);

            });
            DeletePlaceCommmand = new RelayCommand<Guid>(async id =>
            {
                savedListRepository.DeleteSavedListMap(id);
                var places = await GetPlaceList();
                SelectedList.Places = new ObservableCollection<SavedPlaceItem>(places);
            });
        }
        public void SelectPlace(Place place)
        {
            Place = place;
        }

        public async void LoadData(object data)
        {
            SelectedList = data as SavedListItem;
            SelectedList.Places = new ObservableCollection<SavedPlaceItem> { new SavedPlaceItem { Name = "name" } };
            SelectedList.SearchFinishedCommand = SearchFinishedCommand;
            SelectedList.AddPlaceCommand = AddPlaceCommand;
            

            WeakReferenceMessenger.Default.Send<ClearGoogleMarker>(new ClearGoogleMarker());
            var places = await GetPlaceList();

            

            SelectedList.Places = new ObservableCollection<SavedPlaceItem>(places);
        }

        private async Task<List<SavedPlaceItem>> GetPlaceList()
        {
            var placeSavedListResponse = savedListRepository.GetPlaceSavedListMap(SelectedList.Id);

            var places = placeSavedListResponse.Select(async response =>
            {
                var placeId = response.placeId;
                var placeSavedListMapId = response.id;
                var placeResults = await _googleMapContext.placesAPI.PlaceDetailAsync(new GoogleMapSDK.Contract.API.Models.RequestModels.PlaceDetailRequestModel { Place_Id = placeId });


                var place = new GoogleMapSDK.Contract.Models.Place()
                {
                    PlaceId = placeId,
                    Name = placeResults.result.name,
                    Location = new Location(placeResults.result.geometry.location.lat, placeResults.result.geometry.location.lng),
                    Rating = placeResults.result.rating,
                    Address = placeResults.result.formatted_address,

                    Phone = placeResults.result.formatted_phone_number,
                    Website = placeResults.result.website,
                    isOpenNow = placeResults.result.current_opening_hours?.open_now ?? false,
                    CurrentOpeningHours = placeResults.result.current_opening_hours,
                    EditorialSummary = placeResults.result.editorial_summary,
                    Reviews = placeResults.result.reviews
                };
                WeakReferenceMessenger.Default.Send<GoogleMapMarker>(new GoogleMapMarker { Place = place });
                var clickCommand = new  RelayCommand(() =>
                {
                    WeakReferenceMessenger.Default.Send<GoogleMapMarker>(new GoogleMapMarker { Place = place });
                });

                var hasPhoto = placeResults.result.photos.Length > 0;
                if (hasPhoto)
                {
                    var photoReference = await _googleMapContext.placesAPI.PhotoReference(new GoogleMapSDK.Contract.API.Models.RequestModels.PhotoRequest { Photo_reference = placeResults.result.photos.FirstOrDefault()?.photo_reference, MaxWidth = 200 });
                    return new SavedPlaceItem { Id = placeSavedListMapId, Name = placeResults.result.name, Rating = placeResults.result.rating, ReviewCount = placeResults.result.reviews == null ? 0 : placeResults.result.reviews.Count(), PhotoReference = ImageHelper.BitmapToBitmapImage(photoReference), HasPhoto = true, ClickSavedListCommand = clickCommand, DeletePlaceCommand = DeletePlaceCommmand };

                }
                return new SavedPlaceItem { Id = placeSavedListMapId, Name = placeResults.result.name, Rating = placeResults.result.rating, ReviewCount = placeResults.result.reviews == null ? 0 : placeResults.result.reviews.Count(), HasPhoto = false, ClickSavedListCommand = clickCommand, DeletePlaceCommand = DeletePlaceCommmand };
            });

            var p = await Task.WhenAll(places);
            return p.ToList();
        }
    }
}
