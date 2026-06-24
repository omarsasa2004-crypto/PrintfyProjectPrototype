using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElRehabPrinting.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password_Hash { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public DateTime Email_Verified_At { get; set; }
        public string? Refresh_Token { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime Updated_At { get; set; }
        public bool Is_Deleted { get; set; }
        public Employee Employee { get; set; }
        public ICollection<AuditLog> AuditLogs { get; set; }
        public ICollection<DesignFile> DesignFiles  { get; set; }
        public ICollection<Order> OrdersPlaced { get; set; }
        public ICollection<Order> ApprovedOrders { get; set; }
        public ICollection<Payment> Payments { get; set; }
        public ICollection<Purchase> RecordedPurchases { get; set; }
        public ICollection<ProductionJob> AssignedJobs { get; set; }
        public ICollection<ProductionJob> SupervisedJobs { get; set; }

    }
}
