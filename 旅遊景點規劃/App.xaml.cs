using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using GoogleMapSDK.API;
using GoogleMapSDK.UI.WPF;
using IOCDependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wpf.Ui;
using Wpf.Ui.DependencyInjection;
using 旅遊景點規劃.Entities;
using 旅遊景點規劃.ViewModel;
using 旅遊景點規劃.Views.Pages;
using 旅遊景點規劃.Views.Pages.MapPage;
using 旅遊景點規劃.Views.Pages.OverviewPage;
using 旅遊景點規劃.Views.Pages.RoutePlanningPage;
using 旅遊景點規劃.Views.Pages.SavedListDetailPage;
using 旅遊景點規劃.Views.Pages.SavedListPage;
using 旅遊景點規劃.Views.Pages.TripPage;
using ServiceCollection = IOCDependencyInjection.ServiceCollection;

namespace 旅遊景點規劃
{
    /// <summary>
    /// App.xaml 的互動邏輯
    /// </summary>
    public partial class App : Application
    {

        public static IServiceProvider serviceProvider;
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            //DatabaseContext databaseContext = new DatabaseContext();

            // 新增
            //SavedList savedList = new SavedList()
            //{
            //    id = Guid.NewGuid(),
            //    name = "Test",
            //    icon = "icon"
            //};

            //databaseContext.SavedList.Add(savedList);   
            //databaseContext.SaveChanges();


            // 查詢
            //var saveList = databaseContext.SavedList.AsNoTracking().ToList();

            //// 修改
            ////saveList[0].name = "Edited";
            ////databaseContext.SaveChanges();      

            //// 刪除
            //databaseContext.SavedList.RemoveRange(saveList);
            //databaseContext.SaveChanges();




            IServiceCollection collection = new IOCDependencyInjection.ServiceCollection();
            IConfiguration configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
            collection.AddAPIRegistration(configuration);
            collection.AddWPFIKitRegistraction(configuration);
            // 輸入框是 UI 控制項,每個 AutoComplete 都要有自己的實體,覆寫 SDK 的 Singleton 註冊
            collection.AddTransient<GoogleMapSDK.Contract.ComponentContract.AutoCompleteContract.AutoCompleteTextBoxBase,
                GoogleMapSDK.UI.WPF.Components.AutoCompleteTextBox.PlaceAutoComplete.PlaceAutoCompleteTextBox>();
            collection.AddSingleton<MainWindow>();
            collection.AddSingleton<INavigationService, NavigationService>();
            collection.AddSingleton<MainWindowViewModel, MainWindowViewModel>();
            collection.AddSingleton<MapPage>();
            collection.AddSingleton<TripPage>();
            collection.AddSingleton<OverviewPage>();
            collection.AddSingleton<SavedListPage>();
            collection.AddSingleton<SavedListDetailPage>();
            collection.AddSingleton<旅遊景點規劃.Common.INavigationService, 旅遊景點規劃.Common.NavigationService>();
            collection.AddNavigationViewPageProvider();
            collection.AddSingleton<RoutePlanningPage>();
            collection.AddSingleton<RoutePlanningPageViewModel>();
            collection.AddSingleton<SavedListDetailPageViewModel>();
            
            var serviceCollection = (ServiceCollection)collection;
             serviceProvider = serviceCollection.BuildProvider();

            // 在 WPF-UI 初始化完成後覆寫主題 brush,確保品牌色不被還原
            ApplyBrandTheme();

            var window = serviceProvider.GetService<MainWindow>();
            window.Show();
        }

        private static void ApplyBrandTheme()
        {
            var res = Current.Resources;

            SolidColorBrush Brush(byte r, byte g, byte b)
            {
                var b1 = new SolidColorBrush(Color.FromRgb(r, g, b));
                b1.Freeze();
                return b1;
            }

            // 品牌色票
            res["BackgroundBrush"]      = Brush(0x0F, 0x17, 0x2A);
            res["CardBrush"]            = Brush(0x1E, 0x29, 0x3B);
            res["CardHoverBrush"]       = Brush(0x27, 0x34, 0x49);
            res["PrimaryBrush"]         = Brush(0x60, 0xA5, 0xFA);
            res["AccentBrush"]          = Brush(0xFB, 0xBF, 0x24);
            res["TextPrimaryBrush"]     = Brush(0xF1, 0xF5, 0xF9);
            res["TextSecondaryBrush"]   = Brush(0x94, 0xA3, 0xB8);
            res["DividerBrush"]         = Brush(0x33, 0x41, 0x55);
            res["BorderBrush"]          = Brush(0x33, 0x41, 0x55);

            // 覆寫 WPF-UI 主題內建 brush
            res["ApplicationBackgroundBrush"]  = Brush(0x0F, 0x17, 0x2A);
            res["TextFillColorPrimaryBrush"]   = Brush(0xF1, 0xF5, 0xF9);
            res["TextFillColorSecondaryBrush"] = Brush(0x94, 0xA3, 0xB8);
          
        }
    }
}
