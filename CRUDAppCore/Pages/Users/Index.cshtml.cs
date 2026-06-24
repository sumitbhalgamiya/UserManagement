using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CRUDAppCore.Model;
using CRUDAppCore.Models;

namespace CRUDAppCore.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly CRUDAppCore.Models.CRUDAppCoreContext _context;

        public IndexModel(CRUDAppCore.Models.CRUDAppCoreContext context)
        {
            _context = context;
        }

        public IList<User> User { get;set; }

        public async Task OnGetAsync()
        {
            User = await _context.User.ToListAsync();
        }
    }
}
