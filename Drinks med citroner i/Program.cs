namespace Drinks_med_citroner_i
{
    public class Program
    {
        static void Main(string[] args)
        {
            DrinkDBContext db = new DrinkDBContext();

            Ingredient vodka = new Ingredient
            {
                Name = "Vodka"
            };
            Ingredient espresso = new Ingredient
            {
                Name = "Espresso"
            };
            Garnish coffeebeans = new Garnish
            {
                Name = "Coffebeans"
            };

            Drink espressoMartini = new Drink();
            espressoMartini.Name = "espressoMartini";
            espressoMartini.Ingredients.Add(vodka);
            espressoMartini.Ingredients.Add(espresso);
            espressoMartini.Garnishes.Add(coffeebeans);
            db.Drinks.Add(espressoMartini);
            db.SaveChanges();
            

            
            
        }
    }
}
