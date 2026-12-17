namespace TimeBookingSystem.Models
{
    public class UserMaster
    {
        public long userId { get; set; }
        public string DomainID { get; set; }
        public string Empcode { get; set; }
        public string Name { get; set; }
        public string Segment { get; set; }
        public string EmailId { get; set; }        
        public bool Active { get; set; }       
       
    }
}