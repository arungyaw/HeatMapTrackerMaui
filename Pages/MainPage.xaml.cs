using HeatMapTracker.Models;
using HeatMapTracker.PageModels;

namespace HeatMapTracker.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}