namespace BugTrackerApi.Controllers
{
    using BugTrackerApi.Models;
    using Microsoft.AspNetCore.Mvc;


    [ApiController]
    [Route("[controller]")]
    public class BugsController : ControllerBase
    {

        private static readonly List<Bug> bugs = new List<Bug>
        {


            new Bug { Status = "In Progress", Id = 1, Description = "Testing", Severity = 4, Title = "Fix Styling on button" },
            new Bug { Status = "Done", Id = 4, Description = "Testing", Severity = 1, Title = "Add new webpage" },
            new Bug { Status = "Failed", Id = 100, Description = "Testing", Severity = 2, Title = "Unhandled Exception" },
            new Bug { Status = "Complete", Id = 15, Description = "Testing", Severity = 3, Title = "Add webjob to call every 10minutes" }


        };

        [HttpGet]
        public List<Bug> GetAll()
        {
            return bugs;
        }


        [HttpGet("{Id}")]
        public ActionResult<Bug> GetOne(int Id)
        {
            Bug found = bugs.FirstOrDefault(p => p.Id == Id);

            if (found == null)
            {
                return NotFound();
            }

            return found;
        }

        [HttpPost]
        public ActionResult<Bug> Add(Bug newBug)
        {
            newBug.Status = "Open";
            int nextId = bugs.Count == 0 ? 1 : bugs.Max(p => p.Id) + 1;
            newBug.Id = nextId;
            bugs.Add(newBug);
            return Created($"/bugs/{newBug.Id}", newBug);
        }

    }
}
