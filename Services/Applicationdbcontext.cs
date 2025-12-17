using Microsoft.EntityFrameworkCore;

namespace InvoiceApplication.Services
{
    public class Applicationdbcontext : DbContext
    {
        public Applicationdbcontext(DbContextOptions<Applicationdbcontext> options)
            : base(options)
        {
        }

        public DbSet<InvoiceApplication.Models.Invoice> Invoices { get; set; } = null!;

    }
}
