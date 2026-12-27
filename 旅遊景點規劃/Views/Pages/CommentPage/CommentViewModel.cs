using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;
using 旅遊景點規劃.Common;
using static GoogleMapSDK.Contract.API.Models.ResponseModels.PlaceDetailResponseModel;

namespace 旅遊景點規劃.Views.Pages.CommentPage
{
    [AddINotifyPropertyChangedInterface]
    public class CommentViewModel : INavigationAware
    {
        public Review[] Reviews { get; set; }
        
        public void LoadData(object data)
        {
            Reviews = data as Review[];
            
        }
    }
}
