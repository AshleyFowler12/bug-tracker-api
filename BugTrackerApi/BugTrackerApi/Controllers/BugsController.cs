namespace BugTrackerApi.Controllers
{
    using BugTrackerApi.Models;
    using Microsoft.AspNetCore.Mvc;


    [ApiController]
    [Route("[controller]")]
    public class BugsController : ControllerBase
    {
        [HttpGet]
        public List<Bug> GetAll()
        {

            return new List<Bug>
            {

                new Bug { Status = "In Progress", Id = 1, Description = "Testing", Severity = 4 },
                new Bug { Status = "Done", Id = 4, Description = "Testing", Severity = 1 },
                new Bug { Status = "Failed", Id = 100, Description = "Testing", Severity = 2 },
                new Bug { Status = "Complete", Id = 15, Description = "Testing", Severity = 3 }



            };
        }

    }
}
