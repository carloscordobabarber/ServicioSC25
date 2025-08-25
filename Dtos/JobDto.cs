namespace Dtos
{
    public class JobDto
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public int? salary { get; set; }
        public DateTime postedDate { get; set; }
        public string location { get; set; }
        public string company { get; set; }
        public string jobType { get; set; }

    }
}
