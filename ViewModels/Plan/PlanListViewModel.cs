using System.ComponentModel.DataAnnotations;

namespace GYM_Project.ViewModels.Plan
{
    public class PlanListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Desctiption { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
    }
}
