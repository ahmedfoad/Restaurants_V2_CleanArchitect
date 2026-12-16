using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants;

public class RestaurantsService(IRestaurantsRepository restaurantsRepository,
    IMapper mapper,
    ILogger<RestaurantsService> logger) : IRestaurantsService
{

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurants()
    {
        logger.LogInformation("Getting all restaurants");
        var restaurants = await restaurantsRepository.GetAllAsync();
        var restaurantDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
        return restaurantDtos;
    }

    public async Task<RestaurantDto?> GetById(int id)
    {
        logger.LogInformation($"Getting restaurant {id}");
        var restaurant = await restaurantsRepository.GetByIdAsync(id);
        var restaurantDto = mapper.Map<RestaurantDto>(restaurant);
        return restaurantDto;

    }
    public async Task<int> CreateAsync(CreateRestaurantDto createRestaurantDto)
    {
        logger.LogInformation($"Create a new restaurant Name {createRestaurantDto.Name}");

        var restaurant = mapper.Map<Restaurant>(createRestaurantDto);

        var id = await restaurantsRepository.CreateAsync(restaurant);
        return id;
    }
}
