namespace MK_StatusCheck.Models
{
    public class InvoiceLogs
    {
        public int ID { get; set; }
        public string invoiceNumber { get; set; }
        public string taxNumber { get; set; }
        public string responseCode { get; set; }
        public string message { get; set; }
        public DateTime requestTime { get; set; } = DateTime.UtcNow;
    }
}
