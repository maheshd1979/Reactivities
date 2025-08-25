using Reactivities.Domain;
using Reactivities.Persistence;

namespace Reactivities.Application
{
    public class ActivityService : IActivityService
    {

        private readonly IActivityRepository _activityRepository;

        public ActivityService(IActivityRepository activityRepository)
        {
            _activityRepository = activityRepository;
        }
        public async Task Add(Rectivity activity)
        {
            await _activityRepository.Add(activity);
        }

        public async Task Delete(int id)
        {
            await _activityRepository.Delete(id);
        }

        public async Task<IEnumerable<Rectivity>> GetAll()
        {
            return await _activityRepository.GetAll();
        }

        public async Task<Rectivity> GetById(int id) // Change return type to Task<Rectivity>
        {
            return await _activityRepository.GetById(id);
        }

        public async Task Update(Rectivity activity)
        {
            await _activityRepository.Update(activity);
        }
    }
}
