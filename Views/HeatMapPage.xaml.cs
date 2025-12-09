using System;
using System.Linq;
using System.Threading.Tasks;
using HeatMapTracker.Models;
using HeatMapTracker.Services;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace HeatMapTracker.Views
{
    public partial class HeatMapPage : ContentPage
    {
        private readonly LocationDatabase _database;
        private readonly ILocationTrackingService _trackingService;

        public HeatMapPage()
        {
            InitializeComponent();

            // Create SQLite DB helper and tracking service
            _database = new LocationDatabase();
            _trackingService = new LocationTrackingService(_database);
        }

        /// <summary>
        /// When the page appears, draw any existing heat data.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await RefreshHeatMapAsync();
        }

        /// <summary>
        /// Start button: begin periodic GPS tracking.
        /// </summary>
        private async void OnStartClicked(object sender, EventArgs e)
        {
            // Track every 10 seconds (change if you want)
            var started = await _trackingService.StartAsync(TimeSpan.FromSeconds(10));
            if (!started)
            {
                await DisplayAlert("Location",
                    "Unable to start tracking. Check permissions and GPS.",
                    "OK");
                return;
            }

            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
        }

        /// <summary>
        /// Stop button: stop tracking and update heat map.
        /// </summary>
        private async void OnStopClicked(object sender, EventArgs e)
        {
            await _trackingService.StopAsync();

            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;

            await RefreshHeatMapAsync();
        }

        /// <summary>
        /// Clear button: delete all saved locations and clear overlays.
        /// </summary>
        private async void OnClearClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert(
                "Clear",
                "Delete all recorded locations?",
                "Yes",
                "No");

            if (!confirm)
                return;

            await _trackingService.ClearAsync();
            HeatMap.MapElements.Clear();
        }

        /// <summary>
        /// Loads all saved points and draws heat circles on the map.
        /// </summary>
        private async Task RefreshHeatMapAsync()
        {
            HeatMap.MapElements.Clear();

            var points = await _database.GetAllLocationsAsync();
            if (points.Count == 0)
                return;

            // Group points into small lat/lon tiles to approximate a heat map.
            var grouped = points
                .GroupBy(p => new
                {
                    Lat = Math.Round(p.Latitude, 3),
                    Lon = Math.Round(p.Longitude, 3)
                })
                .Select(g => new
                {
                    g.Key.Lat,
                    g.Key.Lon,
                    Count = g.Count()
                })
                .ToList();

            int maxCount = grouped.Max(g => g.Count);

            foreach (var cell in grouped)
            {
                double intensity = (double)cell.Count / maxCount; // 0..1
                var color = GetHeatColor(intensity);

                var circle = new Circle
                {
                    Center = new Location(cell.Lat, cell.Lon),
                    Radius = new Distance(40), // about 40m
                    StrokeWidth = 0,
                    FillColor = color
                };

                HeatMap.MapElements.Add(circle);
            }

            // Center the map roughly on the last recorded point.
            var lastPoint = points
                .OrderByDescending(p => p.TimestampUtc)
                .FirstOrDefault();

            if (lastPoint != null)
            {
                var center = new Location(lastPoint.Latitude, lastPoint.Longitude);
                HeatMap.MoveToRegion(
                    MapSpan.FromCenterAndRadius(center, Distance.FromMeters(500)));
            }
        }

        /// <summary>
        /// Maps an intensity value (0..1) to a semi-transparent color:
        /// low = blue, medium = orange, high = red.
        /// </summary>
        private Color GetHeatColor(double intensity)
        {
            intensity = Math.Clamp(intensity, 0.0, 1.0);

            if (intensity < 0.33)
            {
                // low density – blue
                return Color.FromRgba(0, 0, 255, 80);
            }

            if (intensity < 0.66)
            {
                // medium density – orange
                return Color.FromRgba(255, 165, 0, 100);
            }

            // high density – red
            return Color.FromRgba(255, 0, 0, 120);
        }
    }
}
