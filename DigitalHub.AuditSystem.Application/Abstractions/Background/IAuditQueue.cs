using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Abstractions.Background
{
    public interface IAuditQueue
    {
        ValueTask QueueAsync(AuditEvent auditEvent, CancellationToken cancellationToken = default);
        ValueTask<AuditEvent> DequeueAsync(CancellationToken cancellationToken);

    }
}
