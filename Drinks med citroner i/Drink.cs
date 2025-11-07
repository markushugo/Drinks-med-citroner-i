using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drinks_med_citroner_i
{
    public class Drink
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Ingredient> Ingredients { get; set; }
        public List<Garnish> Garnishes { get; set; }

        public Drink() 
        { 
            Ingredients = new List<Ingredient>();
            Garnishes = new List<Garnish>();
        }

    }
}
