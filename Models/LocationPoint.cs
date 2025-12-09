using SQLite;

namespace HeatMapTracker.Models
{
    /// <summary>
    /// Represents one recorded GPS location, stored in SQLite.
    /// </summary>
    public class LocationPoint
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        // Optional: reported accuracy in meters (can be null)
        public double? Accuracy { get; set; }

        // When we recorded this point (UTC time)
        public DateTime TimestampUtc { get; set; }
    }
}
