using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Features.Enrollments.Commands.EnrollInCourse
{
    public class EnrollInCourseResponse
    {
        public Guid EnrollmentId { get; set; }
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string Message { get; set; } = null!;

    }
}
