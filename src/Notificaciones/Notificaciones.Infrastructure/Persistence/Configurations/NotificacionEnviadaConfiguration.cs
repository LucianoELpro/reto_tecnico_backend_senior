using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notificaciones.Infrastructure.Persistence.Tablas;

namespace Notificaciones.Infrastructure.Persistence.Configurations;

internal sealed class NotificacionEnviadaConfiguration : IEntityTypeConfiguration<NotificacionEnviada>
{
    public void Configure(EntityTypeBuilder<NotificacionEnviada> builder)
    {
        builder.ToTable("notificacion_enviada");
        builder.HasKey(n => n.MessageId);
        builder.Property(n => n.MessageId).ValueGeneratedNever();
        builder.Property(n => n.Para).HasMaxLength(254).IsRequired();
        builder.Property(n => n.Asunto).HasMaxLength(300).IsRequired();
        builder.HasIndex(n => n.IdCarga);
    }
}
