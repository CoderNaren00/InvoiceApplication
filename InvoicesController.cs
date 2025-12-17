using InvoiceApplication.Models;
using InvoiceApplication.Pages.Invoices;
using Microsoft.AspNetCore.Mvc;
using System.Linq; // Ensure LINQ is available

namespace InvoiceApplication
{
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext context;

        public InvoicesController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            // Cast context.Invoices to the correct type (e.g., DbSet<Invoice>)
            var invoices = ((IQueryable<Invoice>)context.Invoices)
                .OrderByDescending(i => i.Id)
                .ToList();

            return View(invoices);
        }

        public IActionResult create()
        {
            return View();
        }
    }
}
