using System;

namespace PartnerPortal.Models
{
    public class Learner
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime? Dob { get; set; }
        public string? Course { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Partner Partner { get; set; } = null!;
    }
}