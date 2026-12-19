using C48_MVCProjectG02.Contexts;
using C48_MVCProjectG02.Entities;
using C48_MVCProjectG02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48_MVCProjectG02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync()
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _dbContext.Plans.FindAsync(id);
        }

        public void Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
