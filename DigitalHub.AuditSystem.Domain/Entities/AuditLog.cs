using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Domain.Entities
{
    public class AuditLog
    {

        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string Action { get; set; } = null!;

        public string EntityName { get; set; } = null!;

        public string EntityId { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Metadata { get; set; }


    }
}
