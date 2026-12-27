using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoogleMapSDK.API.Context;
using 旅遊景點規劃.Entities;
using 旅遊景點規劃.Model.Dto;
using 旅遊景點規劃.Repository.Interface;

namespace 旅遊景點規劃.Repository
{
    public class SavedListRepository : ISavedListRepository
    {
        DatabaseContext databaseContext = new DatabaseContext();
        

        public void CreateSavedList(string name, string icon)
        {
            var savedList = new SavedList() 
            {
                id = Guid.NewGuid(),
                name = name,
                icon = icon,
                createTime = DateTime.Now,  
            };
            databaseContext.SavedList.Add(savedList);
            databaseContext.SaveChanges();
        }

        public void CreateSavedListMap(string placeId, Guid listId)
        {
            var savedListMap = new PlaceSavedList_Map()
            {
                id = Guid.NewGuid(),
                plceId = placeId,
                savedListId = listId
            };
            databaseContext.PlaceSavedList_Map.Add(savedListMap);
            databaseContext.SaveChanges();
        }

        public void DeleteSavedList(Guid id)
        {
            var savedList = databaseContext.SavedList.FirstOrDefault<SavedList>(x => x.id == id);
            databaseContext.SavedList.Remove(savedList);
            databaseContext.SaveChanges();
        }

        public void DeleteSavedListMap(Guid id)
        {
            var savedListMap = databaseContext.PlaceSavedList_Map.FirstOrDefault<PlaceSavedList_Map>(x => x.id == id);
            databaseContext.PlaceSavedList_Map.Remove(savedListMap);
            databaseContext.SaveChanges();
        }

        public IEnumerable<string> GetPlaceIds(Guid id)
        {
            var placeIds = databaseContext.PlaceSavedList_Map.Where(x => x.savedListId == id).Select(x => x.plceId);
            return placeIds;
        }

        public IEnumerable<SavedListMapResponse> GetPlaceSavedListMap(Guid id)
        {
            var placeSavedListMap = databaseContext.PlaceSavedList_Map.Where(x => x.savedListId == id).Select(x =>
            
                new SavedListMapResponse { id = x.id, placeId = x.plceId }
                
            );
            return placeSavedListMap;
        }

        public SavedListResponse GetSavedList(Guid id)
        {
            var savedList = databaseContext.SavedList.FirstOrDefault<SavedList>(x => x.id == id) ?? throw new NullReferenceException();
           
            var savedListReponse = new SavedListResponse()
            {
                id = savedList.id,
                name = savedList.name,
                icon = savedList.icon,
            };
            return savedListReponse;
        }

        public IEnumerable<SavedListResponse> GetSavedLists()
        {
            var savedLists = databaseContext.SavedList.AsNoTracking().OrderByDescending(x=>x.createTime).ToList();
            return savedLists.Select(x => new SavedListResponse() 
            { 
                id = x.id,
                name = x.name,
                icon = x.icon,
            });
        }

        public void UpdateSavedList(UpdateSavedListRequest updateSavedListRequest)
        {
            var savedList = databaseContext.SavedList.FirstOrDefault<SavedList>(x => x.id == updateSavedListRequest.id) ?? throw new NullReferenceException();
            
            if(updateSavedListRequest.name != null)
            {
                savedList.name = updateSavedListRequest.name;
            }
            if (updateSavedListRequest.icon != null)
            {
                savedList.icon = updateSavedListRequest.icon;
            }

            savedList.createTime = DateTime.Now;
            databaseContext.SaveChanges();
        }


    }
}
