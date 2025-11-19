using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MK_StatusCheck.Models;
using Microsoft.Extensions.Caching.Memory;
using System;
using MK_StatusCheck.Data;
namespace MK_StatusCheck.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusCheckController : ControllerBase
    {
        private readonly InvoiceDBContext _db;
        private readonly IMemoryCache _cache;

        public StatusCheckController(InvoiceDBContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        [HttpPost("check")]
        public async Task<InvoiceResponse> InvoiceCheck_Action([FromBody] InvoiceRequestCheck request)
        {

            
            if (string.IsNullOrEmpty(request.taxNumber) || string.IsNullOrEmpty(request.taxNumber))
            {
                var emptyResponse =  new InvoiceResponse
                {
                    invoiceNumber = request.invoiceNumber,
                    taxNumber = request.taxNumber,
                    responseCode = "ERROR",
                    message = "Tüm değerler dolu olmalıdır"
                };
                LogAt( request,emptyResponse);
                return emptyResponse;
                
            }
            return await GetInvoiceCheck(request);

        }
        private async Task<InvoiceResponse> GetInvoiceCheck(InvoiceRequestCheck request)
        {
            string cacheKey = $"{request.taxNumber}-{request.invoiceNumber}";
            if (!_cache.TryGetValue(cacheKey, out InvoiceResponse cachedResponse))
            {
                LogAt(request, cachedResponse);
                return cachedResponse; 
            }
            var invoice = baseInvoice.FirstOrDefault(x =>
            x.invoiceNumber == request.invoiceNumber &&
            x.taxNumber == request.taxNumber);

            if(invoice == null)
            {
                return new InvoiceResponse
                {
                    invoiceNumber = request.invoiceNumber,
                    taxNumber = request.taxNumber,
                    responseCode = "ERROR",
                    message = "böyle bir fatura yok"
                }; 
            }
            

            var log = new InvoiceLogs
            {
                invoiceNumber = invoice.invoiceNumber,
                taxNumber = invoice.taxNumber,
                responseCode = invoice.responseCode,
                message = invoice.message,
                requestTime = DateTime.Now
            };
            _db.InvoiceStatuLogs.Add(log);
            await _db.SaveChangesAsync();
           

            // 2 REJECTED kontrolü
            if (invoice.responseCode == "REJECTED")
            {
                var lastTwo = _db.InvoiceStatuLogs
                    .Where(x => x.invoiceNumber == invoice.invoiceNumber && x.taxNumber == invoice.taxNumber)
                    .OrderByDescending(x => x.requestTime)
                    .Take(2)
                    .ToList();

                if (lastTwo.Count == 2 && lastTwo.All(x => x.responseCode == "REJECTED"))
                {
                    invoice = new InvoiceResponse
                    {
                        invoiceNumber = request.invoiceNumber,
                        taxNumber = request.taxNumber,
                        responseCode = "BLOCKED",
                        message = "Bu faturaya ait art arda 2 red cevabı alındı. Manuel inceleme gerekiyr."
                    };
                }
            }
            _cache.Set(cacheKey, invoice, TimeSpan.FromMinutes(1));
            LogAt(request, invoice,log);
            return invoice;
        }
        private void LogAt( InvoiceRequestCheck request, InvoiceResponse response, InvoiceLogs dbLog = null)
        {
            var correlationId = Guid.NewGuid().ToString();
            Console.WriteLine($"CorrelationId: {correlationId}");
            Console.WriteLine($"Request: {System.Text.Json.JsonSerializer.Serialize(request)}");
            Console.WriteLine($"Response: {System.Text.Json.JsonSerializer.Serialize(response)}");

            if (dbLog != null)
            {
                Console.WriteLine($"Invoice Details : InvoiceNumber={dbLog.invoiceNumber}, ResponseCode={dbLog.responseCode}, RequestTime={dbLog.requestTime}");
            }
        }
        public readonly List<InvoiceResponse> baseInvoice = new()
        {
            new InvoiceResponse
            {
                invoiceNumber = "FAT20251411001",
                taxNumber = "1234567890",
                responseCode = "APPROVED",
                message = "Fatura onaylandı"
            },
            new InvoiceResponse
            {
                invoiceNumber = "FAT20251411002",
                taxNumber = "1234567890",
                responseCode = "REJECTED",
                message = "Hatalı imza"
            }
            ,
            new InvoiceResponse
            {
                invoiceNumber = "MKFAT21212155",
                taxNumber = "999999999",
                responseCode = "REJECTED",
                message = "Hatalı imza"
            }
        };
    }
}
    

