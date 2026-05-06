using Microsoft.AspNetCore.Mvc;
using PizzaApi.Models;

namespace PizzaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzaController : ControllerBase
{
    private static readonly List<Pizza> Pizzas = new()
    {
        new Pizza { Id = 1, Name = "Margherita", Description = "Tomato sauce, mozzarella, basil", Price = 8.99m },
        new Pizza { Id = 2, Name = "Pepperoni", Description = "Tomato sauce, mozzarella, pepperoni", Price = 10.49m },
        new Pizza { Id = 3, Name = "Veggie Supreme", Description = "Tomato sauce, veggies, cheese", Price = 11.25m },
        new Pizza { Id = 4, Name = "BBQ Chicken", Description = "BBQ sauce, chicken, onions", Price = 12.75m }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Pizza>> GetAll()
    {
        return Ok(Pizzas);
    }

    [HttpGet("{id}")]
    public ActionResult<Pizza> GetById(int id)
    {
        var pizza = Pizzas.FirstOrDefault(p => p.Id == id);
        return pizza is not null ? Ok(pizza) : NotFound();
    }

    [HttpPost]
    public ActionResult<Pizza> Create(Pizza pizza)
    {
        pizza.Id = Pizzas.Any() ? Pizzas.Max(p => p.Id) + 1 : 1;
        Pizzas.Add(pizza);
        return CreatedAtAction(nameof(GetById), new { id = pizza.Id }, pizza);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Pizza updatedPizza)
    {
        var pizza = Pizzas.FirstOrDefault(p => p.Id == id);
        if (pizza is null)
        {
            return NotFound();
        }

        pizza.Name = updatedPizza.Name;
        pizza.Description = updatedPizza.Description;
        pizza.Price = updatedPizza.Price;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var pizza = Pizzas.FirstOrDefault(p => p.Id == id);
        if (pizza is null)
        {
            return NotFound();
        }

        Pizzas.Remove(pizza);
        return NoContent();
    }
}
