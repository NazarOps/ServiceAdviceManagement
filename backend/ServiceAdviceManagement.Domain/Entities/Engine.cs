using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class Engine
    {
        public Guid Id { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int OperationalHours { get; set; }
        public Guid DealershipId { get; set; }
        public Guid Version { get; set; }
    }
}
