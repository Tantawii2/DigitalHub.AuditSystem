using DigitalHub.AuditSystem.Application.Abstractions.Background;
using DigitalHub.AuditSystem.Domain.Entities;
using DigitalHub.AuditSystem.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Infrastructure.Persistence.Background
{
    public class AuditBackgroundService : BackgroundService
    {
        private readonly IAuditQueue _auditQueue;      
        private readonly IServiceScopeFactory _scopeFactory; 
        private readonly ILogger<AuditBackgroundService> _logger; 
        public AuditBackgroundService(IAuditQueue auditQueue, IServiceScopeFactory scopeFactory, ILogger<AuditBackgroundService> logger)
        {
            _auditQueue = auditQueue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var auditEvent = await _auditQueue.DequeueAsync(stoppingToken);

                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var auditLog = new AuditLog
                    {
                        UserId = auditEvent.UserId,
                        Action = auditEvent.Action,
                        EntityName = auditEvent.EntityName,
                        EntityId = auditEvent.EntityId,
                        CreatedAt = auditEvent.CreatedAt
                    };

                    dbContext.AuditLogs.Add(auditLog);
                    await dbContext.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation("تم حفظ الـ AuditLog بنجاح");
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "حصل خطأ في حفظ الـ AuditLog");
                }
            }
        }
    }
}
