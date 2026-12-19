using System.ComponentModel.DataAnnotations;

namespace GYM_Project.Entites
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Desctiption Must be Required")]
        [Length(10,500,ErrorMessage = "Desctiption Must be between 10 and 500 character")]
        public string Desctiption { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price Must be Required")]
        [Range(100, 6000, ErrorMessage = "Price Must be between 100 and 6000")]
        public decimal Price{ get; set; }

        [Required(ErrorMessage = "DurationDays Must be Required")]
        [Range(1, 365, ErrorMessage = "DurationDays Must be between 1 and 365")]
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();

    }

}
