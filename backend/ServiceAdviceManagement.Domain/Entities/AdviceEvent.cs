using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class AdviceEvent
    {
        public Guid Id { get; set; }
        public Guid ServiceAdviceId { get; set; }
        public Guid ActorId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public DateTime OccurredAtUtc { get; set; }

    }
}
