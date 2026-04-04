using DigitalHub.AuditSystem.Application.Abstractions.Background;
using DigitalHub.AuditSystem.Application.Abstractions.Persistence;
using DigitalHub.AuditSystem.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Application.Features.Enrollments.Commands.EnrollInCourse
{
    public class EnrollInCourseCommandHandler : IRequestHandler<EnrollInCourseCommand, EnrollInCourseResponse>
    {
        private readonly IApplicationDbContext _context;
        private readonly IAuditQueue _auditQueue;

        public EnrollInCourseCommandHandler(IApplicationDbContext context, IAuditQueue auditQueue)
        {
            _context = context;
            _auditQueue = auditQueue;
        }

        public async Task<EnrollInCourseResponse> Handle(
            EnrollInCourseCommand request,
            CancellationToken cancellationToken)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId, cancellationToken);
            if (!userExists)
                return new EnrollInCourseResponse { Success = false, Message = "User not found." };  

            var courseExists = await _context.Courses.AnyAsync(c => c.Id == request.CourseId, cancellationToken);
            if (!courseExists)
                return new EnrollInCourseResponse { Success = false, Message = "Course not found." };  

            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.UserId == request.UserId && e.CourseId == request.CourseId, cancellationToken);
            if (alreadyEnrolled)
                return new EnrollInCourseResponse { Success = false, Message = "User is already enrolled in this course." };  
            var enrollment = new Enrollment
            {
               
                UserId = request.UserId,
                CourseId = request.CourseId,
                EnrolledAt = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync(cancellationToken);

            var auditEvent = new AuditEvent
            {
                UserId = request.UserId,
                Action = "EnrollCourse",
                EntityName = "Enrollment",
                EntityId = enrollment.Id.ToString(),
                CreatedAt = DateTime.UtcNow,
       
            };

            await _auditQueue.QueueAsync(auditEvent);

            return new EnrollInCourseResponse
            {
                EnrollmentId = enrollment.Id,
                UserId = enrollment.UserId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt,
                Message = "Enrollment completed successfully."
            };
        }
    }

}
