using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Abstractions.Background
{
    public interface IAuditQueue
    {
        Task QueueAsync(AuditEvent auditEvent);
        Task<AuditEvent> DequeueAsync(CancellationToken cancellationToken);
    }
}
