namespace BugTrackerApi.Models
{

    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class Bug
    {
        [EnumDataType(typeof(BugEnum.bugStatus))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public  BugEnum.bugStatus Status { get; set; }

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
