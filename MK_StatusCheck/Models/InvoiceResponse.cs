namespace MK_StatusCheck.Models
{
    public class InvoiceResponse //dönen data formatı
    {
        public string invoiceNumber { get; set; }
        public string taxNumber { get; set; }
        public string responseCode { get; set; }
        public string message { get; set; }
    }
}
