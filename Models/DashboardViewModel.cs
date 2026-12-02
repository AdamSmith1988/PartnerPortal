using System.Collections.Generic;

namespace PartnerPortal.Models
{
    public class DashboardViewModel
    {
        public List<Learner> Learners { get; set; } = new();
        public List<Document> Documents { get; set; } = new();
    }
}