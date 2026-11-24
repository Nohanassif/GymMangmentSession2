using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymMangment.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

       [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" :

                                EndDate > DateTime.Now ? "Active" : "Expired";

        // Foreign Keys & Navigation Properties
        public int MemberId { get; set; }
        public Member Member { get; set; } =default!;

        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
    }
}
