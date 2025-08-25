using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Reactivities.Application;
using Reactivities.Domain;
using System.Diagnostics;

namespace Reactivities.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly IActivityService _activityService;

        public ActivityController(IActivityService activityService)
        {
            _activityService = activityService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Rectivity>> GetById(int id)
        {
            var activity = await _activityService.GetById(id);
            if (activity == null)
            {
                return NotFound();
            }
            return activity;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var activities = await _activityService.GetAll();
            return Ok(activities);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Rectivity activity)
        {
            await _activityService.Add(activity);
            return CreatedAtAction(nameof(GetById), new { id = activity.Id }, activity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Rectivity activity)
        {
            if (id != activity.Id)
            {
                return BadRequest();
            }
            await _activityService.Update(activity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _activityService.Delete(id);
            return NoContent();
        }
    }
}

