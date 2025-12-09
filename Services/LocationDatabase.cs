using HeatMapTracker.Models;
using SQLite;

namespace HeatMapTracker.Services
{
    /// <summary>
    /// Wraps SQLite access for storing and retrieving GPS locations.
    /// </summary>
    public class LocationDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public LocationDatabase()
        {
            // Store DB in the app's local data directory.
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "heatmap_locations.db3");

            _database = new SQLiteAsyncConnection(dbPath);

            // Ensure the table exists.
            _database.CreateTableAsync<LocationPoint>().Wait();
        }

        /// <summary>
        /// Inserts a new location record.
        /// </summary>
        public Task<int> InsertLocationAsync(LocationPoint point)
        {
            return _database.InsertAsync(point);
        }

        /// <summary>
        /// Returns all saved locations.
        /// </summary>
        public Task<List<LocationPoint>> GetAllLocationsAsync()
        {
            return _database.Table<LocationPoint>().ToListAsync();
        }

        /// <summary>
        /// Deletes all saved locations.
        /// </summary>
        public Task<int> DeleteAllAsync()
        {
            return _database.DeleteAllAsync<LocationPoint>();
        }
    }
}
