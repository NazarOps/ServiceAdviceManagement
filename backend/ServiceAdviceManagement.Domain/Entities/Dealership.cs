using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class Dealership
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
