using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Seician_Cristina_lab4.Models;

namespace Seician_Cristina_lab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Seician_Cristina_lab4.Models.PredictionHistory> PredictionHistories { get; set; }
    }
}
