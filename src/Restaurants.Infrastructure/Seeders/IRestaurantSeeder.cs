namespace Restaurants.Infrastructure.Seeders;

public interface IRestaurantSeeder
{
    Task Seed(CancellationToken cancellationToken = default);
}
