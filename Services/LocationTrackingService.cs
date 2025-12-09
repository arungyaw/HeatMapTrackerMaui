using HeatMapTracker.Models;
using Microsoft.Maui.Devices.Sensors;

namespace HeatMapTracker.Services
{
    /// <summary>
    /// Periodically reads device location and saves it into the SQLite database.
    /// </summary>
    public class LocationTrackingService : ILocationTrackingService
    {
        private readonly LocationDatabase _database;
        private IDispatcherTimer? _timer;

        public bool IsTracking { get; private set; }

        public LocationTrackingService(LocationDatabase database)
        {
            _database = database;
        }

        public async Task<bool> StartAsync(TimeSpan interval)
        {
            if (IsTracking)
                return true;

            // Check / request permission at runtime
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                    return false;
            }

            // Set up periodic timer
            _timer = Application.Current?.Dispatcher.CreateTimer();
            if (_timer == null)
                return false;

            _timer.Interval = interval;
            _timer.Tick += async (_, _) => await CaptureLocationAsync();
            _timer.Start();

            IsTracking = true;
            return true;
        }

        public Task StopAsync()
        {
            if (!IsTracking)
                return Task.CompletedTask;

            _timer?.Stop();
            _timer = null;
            IsTracking = false;
            return Task.CompletedTask;
        }

        public Task<List<LocationPoint>> GetAllLocationsAsync()
        {
            return _database.GetAllLocationsAsync();
        }

        public Task ClearAsync()
        {
            return _database.DeleteAllAsync();
        }

        /// <summary>
        /// Reads the current GPS position and saves it.
        /// </summary>
        private async Task CaptureLocationAsync()
        {
            try
            {
                var request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10));

                var location = await Geolocation.Default.GetLocationAsync(request);
                if (location == null)
                    return;

                var point = new LocationPoint
                {
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    Accuracy = location.Accuracy,
                    TimestampUtc = DateTime.UtcNow
                };

                await _database.InsertLocationAsync(point);
            }
            catch (FeatureNotSupportedException)
            {
                // GPS not supported on this device.
            }
            catch (FeatureNotEnabledException)
            {
                // Location disabled in system settings.
            }
            catch (PermissionException)
            {
                // Permission revoked while tracking.
            }
            catch
            {
                // Swallow any unexpected error to avoid crashing the timer.
            }
        }
    }
}
