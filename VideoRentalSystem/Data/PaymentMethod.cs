namespace VideoRentalSystem.Data
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        public string Total_Rental_Fee { get; set; }
        public string Downpayment { get; set; }
        public string Balance { get; set; }
        public string Payment_Method { get; set; }
        public string Payment_Date { get; set; }
    }
}
