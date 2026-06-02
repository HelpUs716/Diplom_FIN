using System.Windows;
using Учет.ViewModels;

namespace Учет.Views
{
    public partial class AssetEditWindow : Window
    {
        public AssetEditWindow(AssetEditViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            this.Closed += AssetEditWindow_Closed;
        }
        //private void AssetEditWindow_Closed(object sender, EventArgs e)
        //{
        //    if (Application.Current.MainWindow is MainWindow mainWindow)
        //    {
        //        mainWindow.RefreshAssets();
        //    }
        //}
        private void AssetEditWindow_Closed(object sender, EventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow mainWindow)
                {
                    mainWindow.RefreshAssets();
                    break;
                }
            }
        }
    }    
}
