namespace MoviaApp.Models
{
    public class MapboxGeocodeResponse
    {
        public required List<Feature> Features { get; set; }
    }

    public class Feature
    {
        public required string Place_name { get; set; }
        public required List<double> Center { get; set; }

        public string PlaceName => Place_name;
    }
}
