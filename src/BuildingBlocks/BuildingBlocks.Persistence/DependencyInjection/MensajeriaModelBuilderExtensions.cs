using BuildingBlocks.Persistence.Inbox;
using BuildingBlocks.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Persistence.DependencyInjection;

public static class MensajeriaModelBuilderExtensions
{
    /// <summary>Tabla "outbox" en el esquema del servicio. El índice parcial hace barata la búsqueda de pendientes.</summary>
    public static ModelBuilder ConfigurarOutbox(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.Entity<OutboxMensaje>(b =>
        {
            b.ToTable("outbox");
            b.HasKey(m => m.Id);
            b.Property(m => m.Id).ValueGeneratedNever();
            b.Property(m => m.Tipo).HasMaxLength(100).IsRequired();
            b.Property(m => m.RoutingKey).HasMaxLength(100).IsRequired();
            b.Property(m => m.Payload).HasColumnType("jsonb").IsRequired();
            b.Property(m => m.CorrelationId).HasMaxLength(64).IsRequired();
            b.HasIndex(m => m.CreadoEn).HasFilter("publicado_en IS NULL");
        });
        return modelBuilder;
    }

    /// <summary>Tabla "inbox": un MessageId por fila. La clave primaria impide procesar dos veces el mismo mensaje.</summary>
    public static ModelBuilder ConfigurarInbox(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.Entity<InboxMensaje>(b =>
        {
            b.ToTable("inbox");
            b.HasKey(m => m.MessageId);
            b.Property(m => m.MessageId).ValueGeneratedNever();
        });
        return modelBuilder;
    }
}
