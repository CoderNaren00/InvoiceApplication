using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using InvoiceApplication.Models;
using InvoiceApplication.Services;

namespace InvoiceApplication.Pages.Invoices
{
    public class IndexModel : PageModel
    {
        private readonly Applicationdbcontext context;

        public List<InvoiceApplication.Models.Invoice> InvoiceList = new();
        public IndexModel(Applicationdbcontext context)
        {
            this.context = context;
        }
        public void OnGet()
        {
            InvoiceList = context.Invoices.OrderByDescending(i => i.Id).ToList();
        }
    }
}
