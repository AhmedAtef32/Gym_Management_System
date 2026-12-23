using GYM_Project.ViewModels.Plan;

namespace GYM_Project.IServices
{
    public interface IPlanServices
    {
        public Task<IEnumerable<PlanListViewModel>> GetAllAsync(CancellationToken cancellationToken = default);

        public Task<UpdatePlanViewModel> GetToUpdateAsync(int id, CancellationToken cancellationToken);
        public Task<int> UpdateAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken cancellationToken);
        public Task<bool> TogglePlanActivationAsync(int id, CancellationToken cancellationToken);

        public Task<bool> hasActiveMemberShip(int id, CancellationToken cancellationToken);
    }
}
