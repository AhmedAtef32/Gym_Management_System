using System.ComponentModel.DataAnnotations;

namespace GYM_Project.Entites
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Desctiption { get; set; } = string.Empty;
        public decimal Price{ get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();

    }

}
