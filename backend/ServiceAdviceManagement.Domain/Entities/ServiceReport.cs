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
        public string InspectionOutcome { get; set; }
        public string ResolutionOutcome { get; set; }
        public string Findings { get; set; }
        public string ActionsTaken { get; set; }
        public int WorkDurationMinutes { get; set; }
        public string Explanation { get; set; }
        public DateTime ReportedAtUtc { get; set; }

    }
}
