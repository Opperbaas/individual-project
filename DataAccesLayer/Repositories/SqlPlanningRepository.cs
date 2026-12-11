using BusinessLayer.Entities;
using DataAccesLayer.Interfaces;
using DataAccesLayer.Database;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLayer.Repositories;

public sealed class SqlPlanningRepository : IPlanningRepository
{
  private readonly ApplicationDbContext _dbContext;

  public SqlPlanningRepository(ApplicationDbContext dbContext)
  {
    _dbContext = dbContext;
  }


  public async Task<Planning> CreateAsync(Planning planning)
  {
    ArgumentNullException.ThrowIfNull(planning);

    _dbContext.SportEvents.Attach(planning.Event);
    _dbContext.Users.Attach(planning.CreatedByUser);
    _dbContext.Plannings.Add(planning);
    await _dbContext.SaveChangesAsync();

    return planning;
  }
}