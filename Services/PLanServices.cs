using GYM_Project.IRepositories;
using GYM_Project.IServices;
using GYM_Project.ViewModels.Plan;

namespace GYM_Project.Services
{
    public class PLanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _mebershipRepository;

        public PLanServices(IPlanRepository _planRepository, IMembershipRepository _mebershipRepository)
        {
            this._planRepository = _planRepository;
            this._mebershipRepository = _mebershipRepository;
        }

        public async Task<IEnumerable<PlanListViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync();

            var planListViewModel = plans.Select(p => new PlanListViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Desctiption = p.Desctiption,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price
            });

            return planListViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);

            if (plan is null || !plan.IsActive)
                return null;


            if (await hasActiveMemberShip(id, cancellationToken))
                return null;

            var EditPlan = new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Desctiption = plan.Desctiption
            };

            return EditPlan;
        }

        public async Task<int> UpdateAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);

            if (plan is null || !plan.IsActive)
                return 0;


            if (await hasActiveMemberShip(id, cancellationToken))
                return 0;

            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Desctiption = UpdatedPlan.Desctiption;
            plan.UpdatedAt = DateTime.Now;


            int result = await _planRepository.UpdateAsync(cancellationToken);

            return result;
        }

        public async Task<bool> TogglePlanActivationAsync(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id,cancellationToken);

            if (plan is null || (plan.IsActive && await hasActiveMemberShip(id, cancellationToken)))
                return false;

            plan.IsActive = !plan.IsActive;

           return await _planRepository.UpdateAsync(cancellationToken) > 0;
        }

        public async Task<bool> hasActiveMemberShip(int id, CancellationToken cancellationToken)
        {
           return await _mebershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
        }

        
    }
}
