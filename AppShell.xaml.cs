using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace HeatMapTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Shows a short toast message using .NET MAUI Community Toolkit.
        /// This is used by existing PageModels like TaskDetailPageModel, MainPageModel, etc.
        /// </summary>
        public static async Task DisplayToastAsync(string message)
        {
            var toast = Toast.Make(message, ToastDuration.Short);
            await toast.Show();
        }
    }
}
