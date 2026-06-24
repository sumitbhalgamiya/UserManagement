using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CRUDAppCore.Model;

namespace CRUDAppCore.Models
{
    public class CRUDAppCoreContext : DbContext
    {
        public CRUDAppCoreContext (DbContextOptions<CRUDAppCoreContext> options)
            : base(options)
        {
        }

        public DbSet<CRUDAppCore.Model.User> User { get; set; }
    }
}
