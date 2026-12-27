using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PropertyChanged;
using Wpf.Ui.Controls;
using 旅遊景點規劃.Command;
using 旅遊景點規劃.Common;
using 旅遊景點規劃.Entities;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.Model.Dto;
using 旅遊景點規劃.Repository;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using RelayCommand = 旅遊景點規劃.Command.RelayCommand;

namespace 旅遊景點規劃.Views.Pages.SavedListPage
{
    [AddINotifyPropertyChangedInterface]
    public class SavedListPageViewModel : INavigationAware
    {
        public string SavedListName { get; set; }
        public string SearchIconText { get; set; }
        public ObservableCollection<SavedListItem> SavedLists { get; set; }

        // 目前點開的清單;null 表示顯示清單總覽
        public SavedListItem SelectedList { get; set; }

        // 點擊清單項目 → 開啟清單內頁
        public ICommand OpenSavedListCommand { get; set; }

        private void OpenSavedList(SavedListItem item)
        {
            // 編輯名稱中的項目不要跳頁
            if (item == null || item.IsEdit) return;
            WeakReferenceMessenger.Default.Send<FrameModel>(new FrameModel { Name = "SavedListDetail", Data = item });
        }

        [DependsOn(nameof(SelectedList))]
        public bool IsDetailOpen => SelectedList != null;

        [DependsOn(nameof(SelectedList))]
        public bool IsOverviewOpen => SelectedList == null;

        public static SavedListRepository savedListRepository = new SavedListRepository();

        public ICommand BackCommand { get; set; }
        public ICommand IconChosenCommand { get; set; }

        public List<DisplayableIcon> FilteredIconsCollection { get; set; } = new List<DisplayableIcon>();

        public List<string> IconSuggestions { get; set; } = new List<string>();
        
        
        // 建立新清單時選擇的圖示(顯示在名稱輸入框左邊)
        public SymbolRegular NewListIcon { get; set; } = SymbolRegular.TextBulletListLtr24;

        private void IconChosen(DisplayableIcon icon)
        {
            NewListIcon = icon.Icon;
        }
        
        public SavedListPageViewModel()
        {
            AddSavedListCommand = new Command.RelayCommand<AutoSuggestBox>(AddSavedList);
            DeleteSavedListCommand = new Command.RelayCommand<Guid>(id => DeleteSavedList(id));
            BackCommand = new RelayCommand(() => SelectedList = null);
            OpenSavedListCommand = new Command.RelayCommand<SavedListItem>(OpenSavedList);
            IconChosenCommand = new Command.RelayCommand<DisplayableIcon>(IconChosen);
            EditSavedListNameCommand = new Command.RelayCommand<EditSavedListNameRequest>(EditSavedList);
            var savedLists = savedListRepository.GetSavedLists();

            var iconNames = Enum.GetNames(typeof(SymbolRegular));
            var icons = new List<DisplayableIcon>();

            iconNames = iconNames.OrderBy(n => n).ToArray();

            foreach (string iconName in iconNames)
            {
                SymbolRegular icon = SymbolGlyph.Parse(iconName);

                icons.Add(
                    new DisplayableIcon
                    {
                        
                        Name = iconName,
                        Icon = icon,
                        Symbol = ((char)icon).ToString(),
                        Code = ((int)icon).ToString("X4"),
                    }
                );
            }

            FilteredIconsCollection = icons.ToList();
            IconSuggestions = iconNames.ToList();
            
            SavedLists = new ObservableCollection<SavedListItem>(savedLists.Select(x => new SavedListItem { Id = x.id, Name = x.name, Icon = Enum.TryParse<SymbolRegular>(x.icon, out var result) ? result : SymbolRegular.Text12, DeleteSavedListCommand = DeleteSavedListCommand, EditSavedListNameCommand = EditSavedListNameCommand}));
            // 假資料,之後再接後端
            //SavedLists = new ObservableCollection<SavedListItem>
            //{
            //    new SavedListItem
            //    {
            //        Name = "未命名清單", Icon = SymbolRegular.TextBulletListLtr24, IconBrush = Brush("#60A5FA"),
            //        Places = new ObservableCollection<SavedPlaceItem>
            //        {
            //            new SavedPlaceItem { Name = "7-ELEVEN 捷盟門市", Rating = 2.9, ReviewCount = 249, Category = "便利店" },
            //        }
            //    },
            //    new SavedListItem
            //    {
            //        Name = "Saved places", Icon = SymbolRegular.Bookmark24, IconBrush = Brush("#2DD4BF"),
            //        Places = new ObservableCollection<SavedPlaceItem>
            //        {
            //            new SavedPlaceItem { Name = "台北 101", Rating = 4.6, ReviewCount = 98213, Category = "觀景台" },
            //            new SavedPlaceItem { Name = "國立故宮博物院", Rating = 4.6, ReviewCount = 52310, Category = "博物館" },
            //        }
            //    },
            //    new SavedListItem
            //    {
            //        Name = "喜愛的地點", Icon = SymbolRegular.Heart24, IconBrush = Brush("#F87171"),
            //        Places = new ObservableCollection<SavedPlaceItem>
            //        {
            //            new SavedPlaceItem { Name = "九份老街", Rating = 4.3, ReviewCount = 41022, Category = "觀光景點" },
            //            new SavedPlaceItem { Name = "士林夜市", Rating = 4.1, ReviewCount = 87456, Category = "夜市" },
            //            new SavedPlaceItem { Name = "陽明山國家公園", Rating = 4.5, ReviewCount = 15873, Category = "國家公園" },
            //        }
            //    },
            //    new SavedListItem { Name = "想去的地點", Icon = SymbolRegular.Flag24,    IconBrush = Brush("#4ADE80") },
            //    new SavedListItem { Name = "旅遊計畫",   Icon = SymbolRegular.Luggage24, IconBrush = Brush("#2DD4BF") },
            //    new SavedListItem { Name = "已加星號的地點", Icon = SymbolRegular.Star24, IconBrush = Brush("#FBBF24"), ShowPlaceCount = false },
            //};
        }

        private void AddSavedList(AutoSuggestBox autoSuggestBox)
        {
            savedListRepository.CreateSavedList(SavedListName, NewListIcon.ToString());
            var savedLists = savedListRepository.GetSavedLists();
            SavedListName = string.Empty;
            autoSuggestBox.Text = string.Empty;
            NewListIcon = SymbolRegular.TextBulletListLtr24;
            SavedLists = new ObservableCollection<SavedListItem>(savedLists.Select(x => new SavedListItem { Id = x.id, Name = x.name, Icon = (SymbolRegular)Enum.Parse(typeof(SymbolRegular),x.icon), DeleteSavedListCommand = DeleteSavedListCommand, EditSavedListNameCommand = EditSavedListNameCommand }));
        }

        private void DeleteSavedList(Guid id)
        {
            savedListRepository.DeleteSavedList(id);
            var savedLists = savedListRepository.GetSavedLists();
            SavedLists = new ObservableCollection<SavedListItem>(savedLists.Select(x => new SavedListItem { Id = x.id, Name = x.name, Icon = (SymbolRegular)Enum.Parse(typeof(SymbolRegular),x.icon), DeleteSavedListCommand = DeleteSavedListCommand , EditSavedListNameCommand = EditSavedListNameCommand }));
        }

        private void EditSavedList(EditSavedListNameRequest editSavedListNameRequest)
        {
            var id = editSavedListNameRequest.Id;
            var name = editSavedListNameRequest.Name;
            var icon = editSavedListNameRequest.Icon;
            savedListRepository.UpdateSavedList(new Model.Dto.UpdateSavedListRequest() { id = id, name = name, icon = icon.ToString() });
            var savedLists = savedListRepository.GetSavedLists();
            SavedLists = new ObservableCollection<SavedListItem>(savedLists.Select(x => new SavedListItem { Id = x.id, Name = x.name, Icon = (SymbolRegular)Enum.Parse(typeof(SymbolRegular), x.icon), DeleteSavedListCommand = DeleteSavedListCommand, EditSavedListNameCommand = EditSavedListNameCommand }));
        }

        public ICommand AddSavedListCommand { get; set; } 

        public ICommand DeleteSavedListCommand { get; set; }
        public ICommand EditSavedListCommand { get; set; }

        public ICommand EditSavedListNameCommand { get; set; }

        public void LoadData(object data)
        {
        }

        private static SolidColorBrush Brush(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }

        
    }
}
