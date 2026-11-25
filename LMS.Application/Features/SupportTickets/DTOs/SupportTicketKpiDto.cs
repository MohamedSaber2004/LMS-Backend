namespace LMS.Application.Features.SupportTickets.DTOs
{
    public class SupportTicketKpiDto
    {
        public int LifetimeTicketsCount { get; set; }
        public decimal LifetimeGrowthPercentage { get; set; }
        public int CurrentlyInProgressCount { get; set; }
        public bool NeedsAttention { get; set; }
        public double AverageResolutionTimeHours { get; set; }
        public string ResolutionTimeBadge { get; set; } = "Super fast";
        public int ResolvedTicketsCount { get; set; }
        public decimal SatisfactionPercentage { get; set; }
    }
}
