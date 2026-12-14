namespace GymMangment.ViewModels.Analytics
{
    // ViewModel holding dashboard summary counts and membership coverage metrics
    public class AnalyticsViewModel
    {
        // Total number of registered members
        public int TotalMembers { get; set; }

        // Number of members with an active membership today
        public int ActiveMembers { get; set; }

        // Total number of trainers
        public int TotalTrainers { get; set; }

        // Number of currently active plans
        public int ActivePlans { get; set; }

        // Session counts broken down by current schedule state
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }

        // Total sessions across all states
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;

        // Percentage of active members guarded against division by zero
        public int ActiveMembersPercentage => TotalMembers == 0 ? 0
            : (int)Math.Round((double)ActiveMembers * 100 / TotalMembers);
    }
}
