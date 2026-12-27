using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Controls;
using Wpf.Ui;
using 旅遊景點規劃.ViewModel;

namespace 旅遊景點規劃
{
    /// <summary>
    /// MainWindow.xaml 的互動邏輯
    /// </summary>
    public partial class MainWindow
    {
        public MainWindowViewModel ViewModel { get; set; }
        private static readonly SolidColorBrush BrandBg =
            new SolidColorBrush(Color.FromRgb(0x0F, 0x17, 0x2A));
        private static readonly SolidColorBrush BrandFg =
            new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));

        static MainWindow()
        {
            BrandBg.Freeze();
            BrandFg.Freeze();
        }

        public MainWindow(MainWindowViewModel viewModel, INavigationService navigationService)
        {
            InitializeComponent();
            ViewModel = viewModel;

            DataContext = this;

            navigationService.SetNavigationControl(RootNavigation);

            ForceBrandColors();
            Loaded += (_, arg) => ForceBrandColors();
        }

        private void ForceBrandColors()
        {
            Background = BrandBg;
            Foreground = BrandFg;
            if (RootNavigation != null)
            {
                RootNavigation.Background = BrandBg;
                RootNavigation.Foreground = BrandFg;
            }
            if (AppTitleBar != null)
            {
                AppTitleBar.Background = BrandBg;
                AppTitleBar.Foreground = BrandFg;
            }
        }

        public INavigationView GetNavigation() => RootNavigation;

        public bool Navigate(Type pageType) => RootNavigation.Navigate(pageType);

        public void SetPageService(INavigationViewPageProvider navigationViewPageProvider) =>
            RootNavigation.SetPageProviderService(navigationViewPageProvider);
    }
}
