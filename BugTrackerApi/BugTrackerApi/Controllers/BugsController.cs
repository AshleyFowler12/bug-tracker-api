namespace BugTrackerApi.Controllers
{
    using BugTrackerApi.Data;
    using BugTrackerApi.Models;
    using Microsoft.AspNetCore.Mvc;


    [ApiController]
    [Route("[controller]")]
    public class BugsController : ControllerBase
    {

        private static readonly List<Bug> bugs = new List<Bug>
        {


           new Bug { Status = BugEnum.bugStatus.Open, Id = 1, Description = "The submit button is displaying incorrectly on smaller screen resolutions. Padding, alignment and hover styling need to be corrected to ensure consistent appearance across devices.", Severity = 4, Title = "Fix Styling on button" },
           new Bug { Status = BugEnum.bugStatus.Done, Id = 4, Description = "Create and implement a new webpage to display additional information about the application. Ensure the page follows the existing design standards and includes navigation links.", Severity = 1, Title = "Add new webpage" },
           new Bug { Status = BugEnum.bugStatus.Failed, Id = 100, Description = "An unhandled exception is occurring when users attempt to submit the registration form. The application crashes without displaying an appropriate error message. Investigate the root cause and implement exception handling.", Severity = 2, Title = "Unhandled Exception" },
           new Bug { Status = BugEnum.bugStatus.Complete, Id = 15, Description = "Implement a scheduled background job that executes every 10 minutes. The job should retrieve pending records, process them and log the execution results for monitoring purposes.", Severity = 3, Title = "Add webjob to call every 10minutes" }


        };

        private readonly BugContext _context;

        public BugsController(BugContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<Bug> GetAll()
        {
            return bugs;
        }


        [HttpGet("{id}")]
        public ActionResult<Bug> GetOne(int id)
        {
            Bug found = bugs.FirstOrDefault(p => p.Id == id);

            if (found == null)
            {
                return NotFound();
            }

            return found;
        }

        [HttpPut("{id}")]
        public ActionResult<Bug> Update(int id, Bug change)
        {
            Bug found = bugs.FirstOrDefault(p => p.Id == id);

            if (found == null)
            {
                return NotFound();
            }

            if (IsMoveValid(found.Status, change.Status) == false)
            {
                return BadRequest("Cannot change status from " + found.Status + " to " + change.Status);
            }

            found.Description = change.Description;
            found.Title = change.Title;
            found.Severity = change.Severity;
            found.Status = change.Status;

            return Ok(found);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Bug found = bugs.FirstOrDefault(p => p.Id == id);

            if (found == null)
            {
                return NotFound();
            }

            bugs.Remove(found);
            return NoContent();
        }




        [HttpPost]
        public ActionResult<Bug> Add(Bug newBug)
        {
            newBug.Status = BugEnum.bugStatus.Open;
            int nextId = bugs.Count == 0 ? 1 : bugs.Max(p => p.Id) + 1;
            newBug.Id = nextId;
            bugs.Add(newBug);
            return Created($"/bugs/{newBug.Id}", newBug);
        }


        private static bool IsMoveValid(BugEnum.bugStatus from, BugEnum.bugStatus to) 
        {
            if (from == to)
            {
                return true;
            }
            
            if (from == BugEnum.bugStatus.Open && to == BugEnum.bugStatus.InProgress)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.Open && to == BugEnum.bugStatus.Failed)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.Open && to == BugEnum.bugStatus.Done)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.InProgress && to == BugEnum.bugStatus.Done)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.InProgress && to == BugEnum.bugStatus.Failed)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.InProgress && to == BugEnum.bugStatus.Open)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.Failed && to == BugEnum.bugStatus.InProgress)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.Failed && to == BugEnum.bugStatus.Done)
            {
                return true;
            }

            if (from == BugEnum.bugStatus.Done && to == BugEnum.bugStatus.InProgress)
            {
                return true;
            }


            return false;
        }



    }
}
