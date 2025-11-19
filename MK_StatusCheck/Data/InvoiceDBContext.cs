using Microsoft.EntityFrameworkCore;
using MK_StatusCheck.Models;
using MK_StatusCheck.Data;

namespace MK_StatusCheck.Data
{
    public class InvoiceDBContext : DbContext
    {
        public InvoiceDBContext(DbContextOptions<InvoiceDBContext> options)
            : base(options)
        {
        }

        public DbSet<InvoiceLogs> InvoiceStatuLogs { get; set; }
    }
}
