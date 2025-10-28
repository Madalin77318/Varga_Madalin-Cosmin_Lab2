using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Varga_Madalin_Cosmin_Lab2.Data;
using Varga_Madalin_Cosmin_Lab2.Migrations;
using Varga_Madalin_Cosmin_Lab2.Models;

namespace Varga_Madalin_Cosmin_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Varga_Madalin_Cosmin_Lab2.Data.Varga_Madalin_Cosmin_Lab2Context _context;

        public IndexModel(Varga_Madalin_Cosmin_Lab2.Data.Varga_Madalin_Cosmin_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
           
            Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .ToListAsync();
         
            
        }
    }
}
