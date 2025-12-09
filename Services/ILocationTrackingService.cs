using HeatMapTracker.Models;

namespace HeatMapTracker.Services
{
    /// <summary>
    /// Defines operations for tracking and retrieving location data.
    /// </summary>
    public interface ILocationTrackingService
    {
        /// <summary>
        /// Indicates whether tracking is currently active.
        /// </summary>
        bool IsTracking { get; }

        /// <summary>
        /// Starts tracking, capturing a location at the given interval.
        /// Returns false if permissions or GPS are not available.
        /// </summary>
        Task<bool> StartAsync(TimeSpan interval);

        /// <summary>
        /// Stops tracking if active.
        /// </summary>
        Task StopAsync();

        /// <summary>
        /// Gets all saved location points.
        /// </summary>
        Task<List<LocationPoint>> GetAllLocationsAsync();

        /// <summary>
        /// Deletes all saved location points.
        /// </summary>
        Task ClearAsync();
    }
}
