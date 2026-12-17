using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TimeBookingSystem.Models
{
    public class TimesheetModel
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public string EmpCode { get; set; }
        public string OrderId { get; set; }
        public string OrderDescription { get; set; }
        public string ActivityType { get; set; }
        public string ActivityDescription { get; set; }
        public string Remark { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Hrs { get; set; }
        public string Date { get; set; }
        public bool IsSubmited { get; set; }   

    }
}