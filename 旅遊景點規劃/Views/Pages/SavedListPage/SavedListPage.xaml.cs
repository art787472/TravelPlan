using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace 旅遊景點規劃.Views.Pages.SavedListPage
{
    public partial class SavedListPage : Page
    {
        public SavedListPage()
        {
            InitializeComponent();
            this.DataContext = new SavedListPageViewModel();
        }

        // 左鍵點「⋮」時打開選單
        private void MoreButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.ContextMenu != null)
            {
                button.ContextMenu.PlacementTarget = button;
                button.ContextMenu.Placement = PlacementMode.Bottom;
                button.ContextMenu.IsOpen = true;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
