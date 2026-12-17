namespace TimeBookingSystem.Models
{
    public class ExportTimesheetModel
    {
        public long Id { get; set; }
        public long SR_NO { get; set; }
        public string PROFILE { get; set; }
        public string EMPLOYEENUMBER { get; set; }
        public string REC_ORDER { get; set; }
        public string ACTTYPE { get; set; }
        public string CATSHOURS { get; set; }
        public string WORKDATE { get; set; }
        public string ORDER_STATUS_DOTNET { get; set; }
        public string Employee_Name { get; set; }
        public string EmpCode { get; set; }
        public string Email_ID { get; set; }
        public string Segment { get; set; }        
        public string OrderId { get; set; }
        public string ActivityType { get; set; }
        public string OrderDescription { get; set; }        
        public string ActivityDescription { get; set; }
        public string Remark { get; set; }
        public string Date { get; set; }

        public string CreatedOn { get; set; }

        //public string StartTime { get; set; }
        //public string EndTime { get; set; }
        public string Hrs { get; set; } 
        public  string  CostCenter { get; set; }
    }
}