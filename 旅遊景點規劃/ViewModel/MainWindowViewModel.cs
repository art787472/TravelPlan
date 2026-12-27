using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf.Ui.Controls;

namespace 旅遊景點規劃.ViewModel
{
    public class MainWindowViewModel
    {
        private bool _isInitialized = false;


        private string _applicationTitle = string.Empty;


        private ObservableCollection<object> _navigationItems = new ObservableCollection<object>();


        private ObservableCollection<object> _navigationFooter = new ObservableCollection<object>();




        public string ApplicationTitle
        {
            get { return _applicationTitle; }
            set { _applicationTitle = value; }
        }

        public ObservableCollection<object> NavigationItems
        {
            get { return _navigationItems; }
            set { _navigationItems = value; }
        }

        public ObservableCollection<object> NavigationFooter
        {
            get { return _navigationFooter; }
            set { _navigationFooter = value; }
        }


        public MainWindowViewModel()
        {
            if (!_isInitialized)
            {
                InitializeViewModel();
            }
        }

        private void InitializeViewModel()
        {
            ApplicationTitle = "WPF UI - MVVM Demo";

            NavigationItems = new ObservableCollection<object>()
            {
                new NavigationViewItem()
            {
                Content = "Map",
                Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
                TargetPageType = typeof(Views.Pages.MapPage.MapPage),
            },    new NavigationViewItem()
{
    Content = "Trip",
    Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
    TargetPageType = typeof(Views.Pages.TripPage.TripPage),
},

            };

            NavigationFooter = new ObservableCollection<object>()
            {
            //    new NavigationViewItem()
            //{
            //    Content = "Settings",
            //    Icon = new SymbolIcon { Symbol = SymbolRegular.Settings24 },
            //    TargetPageType = typeof(Views.Pages.SettingsPage),
            //},
        };



            _isInitialized = true;
        }
    }
}
