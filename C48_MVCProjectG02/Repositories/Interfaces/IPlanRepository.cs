using C48_MVCProjectG02.Entities;

namespace C48_MVCProjectG02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync();
        Task<Plan?> GetByIdAsync(int id);
        void Update(Plan plan);
        Task<int> SaveChangesAsync();
    }
}
