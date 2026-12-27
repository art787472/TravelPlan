using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PropertyChanged;
using Wpf.Ui.Controls;
using 旅遊景點規劃.Model;
using 旅遊景點規劃.Model.Dto;

namespace 旅遊景點規劃.Views.Pages.SavedListPage
{
    // 清單列表的單一項目(僅供 UI 顯示)
    [AddINotifyPropertyChangedInterface]
    public class SavedListItem

    {

        public SavedListItem()
        {
            ClickEdit = new Command.RelayCommand(() =>
            {
                IsEdit = true;
                NewName = Name;
                NewIcon = Icon;
            });
            EditFinish = new Command.RelayCommand(() => IsEdit = false);
            IconChosenCommand = new Command.RelayCommand<DisplayableIcon>((DisplayableIcon icon) => { NewIcon = icon.Icon; });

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

        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NewName { get; set; }
        public string Description { get; set; }
        public SymbolRegular Icon { get; set; }

        public SymbolRegular NewIcon { get; set; }
        public Brush IconBrush { get; set; }

        // false 表示不顯示地點數量(例如「已加星號的地點」)
        public bool ShowPlaceCount { get; set; } = true;

        public ObservableCollection<SavedPlaceItem> Places { get; set; } = new ObservableCollection<SavedPlaceItem>();

        [DependsOn(nameof(Places), nameof(ShowPlaceCount))]
        public string Subtitle => ShowPlaceCount ? $"私人·{Places.Count} 個地點" : "私人";
        public ICommand DeleteSavedListCommand { get; set; }

        public bool IsEdit { get; set; } = false;
        public bool IsNotEdit => !IsEdit;

        public ICommand EditSavedListNameCommand { get; set; }

        public ICommand ClickEdit { get; set; }


        public EditSavedListNameRequest EditSavedListNameRequest => new EditSavedListNameRequest { Id = Id, Name = NewName, Icon = NewIcon };

        public ICommand EditFinish { get; set; }

        public List<DisplayableIcon> FilteredIconsCollection { get; set; } = new List<DisplayableIcon>();

        public ICommand IconChosenCommand { get; set; }
        public ICommand SearchFinishedCommand { get; set; }
        public ICommand AddPlaceCommand { get; set; }
        
    }


    // 清單內的地點(僅供 UI 顯示)
    [AddINotifyPropertyChangedInterface]
    public class SavedPlaceItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PhotoUrl { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public string Category { get; set; }
        public BitmapImage PhotoReference { get; set; }

        public bool HasPhoto { get; set; }
        public string RatingText => Rating.ToString("0.0");
        public string ReviewCountText => $"({ReviewCount:N0})";
        public ICommand ClickSavedListCommand { get; set; } 
        public ICommand DeletePlaceCommand { get; set; }
    }
}
