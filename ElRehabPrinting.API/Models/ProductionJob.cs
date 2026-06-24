using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class ProductionJob
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int? Assigned_Worker_Id { get; set; }
        public int Created_By_Supervisor_Id { get; set; }
        public string Production_Status { get; set; }
        public DateTime Started_At { get; set; }
        public DateTime Finished_At { get; set; }
        public DateOnly Estimated_Completion { get; set; }
        public string Worker_Notes { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public User CreatedBySupervisor { get; set; }
        public User? AssignedWorker { get; set; }
        public Order Order { get; set; }
    }
}
