using DigitalHub.AuditSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.AuditSystem.Infrastructure.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Action)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.EntityName)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(x => x.EntityId)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(x => x.CreatedAt)
                    .IsRequired();

            builder.Property(x => x.Metadata)
                    .HasColumnType("TEXT");
        }
    }
}
