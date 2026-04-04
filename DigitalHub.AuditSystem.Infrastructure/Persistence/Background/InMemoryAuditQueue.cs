using DigitalHub.AuditSystem.Application.Abstractions.Background;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Infrastructure.Persistence.Background
{
    public class InMemoryAuditQueue : IAuditQueue
    {
        private readonly Channel<AuditEvent> _channel;

        public InMemoryAuditQueue()
        {
            _channel = Channel.CreateUnbounded<AuditEvent>();
        }

        public async Task QueueAsync(AuditEvent auditEvent)
        {
            await _channel.Writer.WriteAsync(auditEvent);
        }
        public async Task<AuditEvent> DequeueAsync(CancellationToken cancellationToken)
        {
            return await _channel.Reader.ReadAsync(cancellationToken);
        }
    }

}
