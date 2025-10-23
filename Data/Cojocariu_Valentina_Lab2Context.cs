using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Cojocariu_Valentina_Lab2.Models;

namespace Cojocariu_Valentina_Lab2.Data
{
    public class Cojocariu_Valentina_Lab2Context : DbContext
    {
        public Cojocariu_Valentina_Lab2Context (DbContextOptions<Cojocariu_Valentina_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Cojocariu_Valentina_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Cojocariu_Valentina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Cojocariu_Valentina_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
