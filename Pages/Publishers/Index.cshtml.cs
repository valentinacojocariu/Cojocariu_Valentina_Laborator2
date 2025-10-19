using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cojocariu_Valentina_Lab2.Data;
using Cojocariu_Valentina_Lab2.Models;

namespace Cojocariu_Valentina_Lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Cojocariu_Valentina_Lab2.Data.Cojocariu_Valentina_Lab2Context _context;

        public IndexModel(Cojocariu_Valentina_Lab2.Data.Cojocariu_Valentina_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Publisher.ToListAsync();
        }
    }
}
