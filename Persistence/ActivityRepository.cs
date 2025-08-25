using Reactivities.Domain;

namespace Reactivities.Persistence
{
    public class ActivityRepository : IActivityRepository
    {
        public List<Rectivity> activityList = new List<Rectivity>();
        public ActivityRepository()
        {
            activityList.Add(new Rectivity
            {
                Id = 1,//Guid.NewGuid(),
                Title = "Past Activity 1",
                Date = DateTime.Now.AddMonths(-2),
                Description = "Activity 2 months ago",
                Category = "drinks",
                City = "London",
                Venue = "Pub"
            });
            activityList.Add(new Rectivity
            {
                Id = 2,//Guid.NewGuid(),
                Title = "Past Activity 2",
                Date = DateTime.Now.AddMonths(-1),
                Description = "Activity 1 month ago",
                Category = "culture",
                City = "Paris",
                Venue = "Louvre"
            });
            activityList.Add(new Rectivity
            {
                Id = 3,//Guid.NewGuid(),
                Title = "Live Music Night",
                Date = DateTime.Now.AddDays(2),
                Description = "Enjoy live music performances from local artists.",
                Category = "Music",
                City = "Los Angeles",
                Venue = "The Roxy Theatre"
            });
            activityList.Add(new Rectivity
            {
                Id = 4,//Guid.NewGuid(),
                Title = "Art Exhibition Opening",
                Date = DateTime.Now.AddDays(3),
                Description = "Discover new artworks from emerging artists.",
                Category = "Art",
                City = "Chicago",
                Venue = "Art Institute of Chicago"
            });



        }
        public async Task Add(Rectivity activity)
        {
            //activity.Id = Guid.NewGuid();
            activityList.Add(activity);
        }

        public async Task Delete(int id)
        {
            var activity = activityList.FirstOrDefault(a => a.Id == id);
            if (activity != null)
            {
                activityList.Remove(activity);
            }
        }

        public async Task<IEnumerable<Rectivity>> GetAll()
        {
            return await Task.FromResult(activityList);

        }

        public async Task<Rectivity> GetById(int id)
        {
            return await Task.FromResult(activityList.FirstOrDefault(a => a.Id == id));
        }

        public async Task Update(Rectivity activity)
        {
            var existingActivity = activityList.FirstOrDefault(a => a.Id == activity.Id);
            if (existingActivity != null)
            {
                existingActivity.Title = activity.Title;
                existingActivity.Date = activity.Date;
                existingActivity.Description = activity.Description;
                existingActivity.Category = activity.Category;
                existingActivity.City = activity.City;
                existingActivity.Venue = activity.Venue;
            }
        }
    }
}
