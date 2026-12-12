using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class ServiceReport
    {
        public Guid Id { get; set; }
        public Guid ServiceAdviceId { get; set; }
        public Guid ReportedById { get; set; }
        public string InspectionOutcome { get; set; } = string.Empty;
        public string ResolutionOutcome { get; set; } = string.Empty;
        public string Findings { get; set; } = string.Empty;
        public string ActionsTaken { get; set; } = string.Empty;
        public int WorkDurationMinutes { get; set; }
        public string Explanation { get; set; } = string.Empty;
        public DateTime ReportedAtUtc { get; set; }

    }
}
