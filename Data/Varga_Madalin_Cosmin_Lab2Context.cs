using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Varga_Madalin_Cosmin_Lab2.Models;

namespace Varga_Madalin_Cosmin_Lab2.Data
{
    public class Varga_Madalin_Cosmin_Lab2Context : DbContext
    {
        public Varga_Madalin_Cosmin_Lab2Context (DbContextOptions<Varga_Madalin_Cosmin_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Varga_Madalin_Cosmin_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Varga_Madalin_Cosmin_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Varga_Madalin_Cosmin_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Varga_Madalin_Cosmin_Lab2.Models.Category> Category { get; set; } = default!;

    }
}
