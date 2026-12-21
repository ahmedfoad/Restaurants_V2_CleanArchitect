namespace Restaurants.Domain.Entities;

public class TestTable
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }

    public int? KiloCalories { get; set; }

    public int RestaurantId { get; set; }
}
