using System.Threading.Tasks;

namespace BlazingPizza.Data;

public class PizzaService
{
    public Task<Pizza[]> GetPizzasAsync()
    {
        // Call your data access technology here. Return sample data for now.
        var pizzas = new Pizza[]
        {
            new Pizza { PizzaId = 1, Name = "Margherita", Description = "Tomato, mozzarella, basil", Price = 8.99m, Vegetarian = true, Vegan = false },
            new Pizza { PizzaId = 2, Name = "Pepperoni", Description = "Pepperoni, cheese", Price = 9.99m, Vegetarian = false, Vegan = false },
            new Pizza { PizzaId = 3, Name = "Vegan Special", Description = "Tomato, veggies, vegan cheese", Price = 10.50m, Vegetarian = true, Vegan = true }
        };

        return Task.FromResult(pizzas);
    }
}