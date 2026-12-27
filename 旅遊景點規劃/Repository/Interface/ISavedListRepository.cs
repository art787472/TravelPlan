using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 旅遊景點規劃.Entities;
using 旅遊景點規劃.Model.Dto;

namespace 旅遊景點規劃.Repository.Interface
{
    public interface ISavedListRepository
    {
        
        SavedListResponse GetSavedList(Guid id);
        IEnumerable<SavedListResponse> GetSavedLists();

        void CreateSavedList(string name, string icon);

        void UpdateSavedList(UpdateSavedListRequest updateSavedListRequest);
        void DeleteSavedList(Guid id);

        IEnumerable<SavedListMapResponse> GetPlaceSavedListMap(Guid id);

        void CreateSavedListMap(string placeId, Guid listId);
        void DeleteSavedListMap(Guid listId);

    }
}
