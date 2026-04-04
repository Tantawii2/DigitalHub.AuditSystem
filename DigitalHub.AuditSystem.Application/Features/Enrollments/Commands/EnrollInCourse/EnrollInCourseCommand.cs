using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Features.Enrollments.Commands.EnrollInCourse
{
    public record EnrollInCourseCommand(int UserId, int CourseId) : IRequest<EnrollInCourseResponse>;

}
