using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class ServiceAdvice
    {
        public Guid Id { get; set; }
        public Guid EngineId { get; set; }
        public Guid DealershipId { get; set; }
        public Guid AnalystId { get; set; }
        public Guid? AssignedTechnicianId { get; set; }
        public Guid? ClosedById { get; set; }
        public string Title { get; set; }
        public string Instruction { get; set; }
        public string Type { get; set; }
        public string Priority { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? AssignedAtUtc { get; set; }
        public DateTime? StartedAtUtc { get; set; }
        public DateTime? ReportedAtUtc { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
        public DateTime? CancelledAtUtc { get; set; }
        public Guid Version { get; set; }
    }
}
