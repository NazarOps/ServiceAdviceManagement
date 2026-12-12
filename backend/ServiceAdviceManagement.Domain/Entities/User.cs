using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAdviceManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public Guid? DealershipId { get; set; }
        public bool IsActive { get; set; }
    }
}
