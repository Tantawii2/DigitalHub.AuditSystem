using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Features.Enrollments.Commands.EnrollInCourse
{
    public class EnrollInCourseResponse
    {
        public bool Success { get; set; }
        public int EnrollmentId { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string Message { get; set; } = null!;
    }

}
