namespace VideoRentalSystem.Data
{
    public class MovieData
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public string Director { get; set; }
        public string Copies { get; set; }
        public int Rating { get; set; }
        public decimal RentalPrice { get; set; }
        public string AvailabilityStatus { get; set; }
    }
}
