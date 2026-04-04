using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Features.AuditLogs.Queries.GetAuditLogs
{
    public record GetAuditLogsQuery() : IRequest<List<AuditLogDto>>;

}
