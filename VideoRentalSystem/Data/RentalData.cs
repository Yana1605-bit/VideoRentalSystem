namespace VideoRentalSystem.Data
{
    public class RentalData
    {
        public string Id { get; set; }
        public string Customer_Name { get; set; }
        public string VideoTitle { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal RentalFee { get; set; }
        public decimal? LateFee { get; set; }
        public decimal? TotalFees { get; set; }
    }
}
