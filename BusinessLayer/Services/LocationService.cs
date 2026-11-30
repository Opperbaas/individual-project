using BusinessLayer.Entities;
using BusinessLayer.Interfaces;

namespace BusinessLayer.Services;

public sealed class LocationService : ILocationService
{
  private readonly ILocationRepository _locationRepository;

  public LocationService(ILocationRepository locationRepository)
  {
    _locationRepository = locationRepository;
  }

  public Task<Location> CreateAsync(
    string locationName,
    string locationType,
    int capacity,
    string description)
  {
    ValidateLocation(locationName, locationType, capacity);

    return _locationRepository.CreateAsync(new Location
    {
      Name = locationName.Trim(),
      LocationType = locationType.Trim(),
      Capacity = capacity,
      Description = description?.Trim() ?? ""
    });
  }

  public Task<IReadOnlyList<Location>> GetAllAsync()
  {
    return _locationRepository.GetAllAsync();
  }

  public Task<Location?> GetByIdAsync(int locationId)
  {
    if (locationId <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(locationId));
    }

    return _locationRepository.GetByIdAsync(locationId);
  }

  public async Task UpdateAsync(
    int locationId,
    string locationName,
    string locationType,
    int capacity,
    string description)
  {
    if (locationId <= 0)
    {
      throw new ArgumentException("De locatie is ongeldig.");
    }

    ValidateLocation(locationName, locationType, capacity);

    await _locationRepository.UpdateAsync(new Location
    {
      LocationId = locationId,
      Name = locationName.Trim(),
      LocationType = locationType.Trim(),
      Capacity = capacity,
      Description = description?.Trim() ?? ""
    });
  }

  public Task DeleteAsync(int locationId)
  {
    if (locationId <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(locationId));
    }

    return _locationRepository.DeleteAsync(locationId);
  }

  private static void ValidateLocation(
    string locationName,
    string locationType,
    int capacity)
  {
    if (string.IsNullOrWhiteSpace(locationName))
    {
      throw new ArgumentException(
        "Een locatie moet een naam hebben.",
        nameof(locationName));
    }

    if (string.IsNullOrWhiteSpace(locationType))
    {
      throw new ArgumentException(
        "Een locatie moet een type hebben.",
        nameof(locationType));
    }

    if (capacity <= 0)
    {
      throw new ArgumentException(
        "De capaciteit moet groter dan nul zijn.",
        nameof(capacity));
    }
  }
}
