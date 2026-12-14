using GymMangment.Entities;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Analytics;

namespace GymMangment.Services.Classes
{
    // Service implementation for computing dashboard statistics
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IPlanRepository _planRepository;

        // Inject required repositories through the constructor
        public AnalyticsService(
            IGenericRepository<Member> memberRepository,
            IGenericRepository<Trainer> trainerRepository,
            IGenericRepository<Session> sessionRepository,
            IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }

        // Gather dashboard statistics and counts for members, plans, trainers, and sessions
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            // Load plans and count active ones
            var allPlans = await _planRepository.GetPlansAsync(ct);
            var activePlans = allPlans.Where(p => p.IsActive);

            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(
                    m => m.Memberships.Any(s => s.StartDate <= now && s.EndDate > now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate <= now, ct)
            };
        }
    }
}
