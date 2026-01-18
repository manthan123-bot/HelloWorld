
    public class Job
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public DateTime PostedDate { get; set; } = DateTime.UtcNow;
    }
