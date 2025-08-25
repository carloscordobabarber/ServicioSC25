using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Job
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(20)]
        public string Title { get; set; }
        [Required, MaxLength(1000)]
        public string Description { get; set; }
       
        public int? Salary { get; set; }
        public DateTime PostedDate { get; set; }
        [Required, MaxLength(20)]
        public string Location { get; set; }
        [Required, MaxLength(20)]
        public string Company { get; set; }
        [Required, MaxLength(20)]
        public string JobType { get; set; }


    }
}
