using BusinessLayer.Entities;
using BusinessLayer.Interfaces;
using DataAccesLayer.Interfaces;
using BusinessLayer.Services;

namespace BusinessLayer.Tests;

public sealed class LocationServiceTests
{
    [Fact]
    public async Task CreateAsync_PassesLocationToRepositoryThroughInterface()
    {   // Arrange
        var repository = new FakeLocationRepository();
        var service = new LocationService(repository);

        // Act
        var result = await service.CreateAsync(
            "  Sporthal  ",
            "  Binnen  ",
            20,
            "  Grote zaal  ");
        
        // Assert
        var savedLocation = Assert.IsType<Location>(repository.CreatedLocation);
        Assert.Equal("Sporthal", savedLocation.Name);
        Assert.Equal("Binnen", savedLocation.LocationType);
        Assert.Equal(20, savedLocation.Capacity);
        Assert.Equal("Grote zaal", savedLocation.Description);
        Assert.Same(savedLocation, result);
    }

    private sealed class FakeLocationRepository : ILocationRepository
    {
        public Location? CreatedLocation { get; private set; }

        public Task<Location> CreateAsync(Location location)
        {
            CreatedLocation = location;
            return Task.FromResult(location);
        }

        public Task<Location?> GetByIdAsync(int locationId) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<Location>> GetAllAsync() =>
            throw new NotSupportedException();

        public Task UpdateAsync(
            int locationId,
            string locationName,
            string locationType,
            int capacity,
            string description) =>
            throw new NotSupportedException();

        public Task DeleteAsync(int locationId) =>
            throw new NotSupportedException();
    }
}
