using Microsoft.AspNetCore.Identity;

namespace PartnerPortal.Models
{
    public class Partner
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        // Link to Identity user
        public string UserId { get; set; } = "";

        public IdentityUser? User { get; set; }

        public List<Learner>? Learners { get; set; }

        public List<Document>? Documents { get; set; }
    }
}