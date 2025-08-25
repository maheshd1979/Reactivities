using Reactivities.Domain;

namespace Reactivities.Persistence
{
    public interface IActivityRepository
    {
        Task<Rectivity> GetById(int id); // Change return type to Task<Rectivity>
        Task<IEnumerable<Rectivity>> GetAll();
        Task Add(Rectivity activity);
        Task Update(Rectivity activity);
        Task Delete(int id);
    }
}
