using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drinks_med_citroner_i
{
    public class DrinkDBContext : DbContext
    {
        public DrinkDBContext() { }

        public DrinkDBContext(DbContextOptions<DrinkDBContext> options) : base(options) { }

        public virtual DbSet<Drink> Drinks { get; set; }
        public virtual DbSet<Garnish> Garnishes { get; set; }
        public virtual DbSet<Ingredient> Ingredients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLlocaldb; database=Drinks; encrypt=false; integrated security=true;");

    }
}
