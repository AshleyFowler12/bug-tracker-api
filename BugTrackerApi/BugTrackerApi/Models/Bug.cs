namespace BugTrackerApi.Models
{

    using System.ComponentModel.DataAnnotations;
    public class Bug
    {
        public  string Status { get; set; } 


        public  int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public  string Description { get; set; }

        [Range(1, 4)]
        public  int Severity { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10)]
        public  string Title { get; set; }




    }
}
