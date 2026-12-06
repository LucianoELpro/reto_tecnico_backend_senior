using Control.Domain.Cargas;
using Control.Infrastructure.Persistence.Tablas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Control.Infrastructure.Persistence.Configurations;

internal sealed class RegistroHistorialConfiguration : IEntityTypeConfiguration<RegistroHistorial>
{
    public void Configure(EntityTypeBuilder<RegistroHistorial> builder)
    {
        builder.ToTable("carga_estado_historial");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).UseIdentityAlwaysColumn();
        builder.Property(h => h.EstadoAnterior).HasMaxLength(20).IsRequired();
        builder.Property(h => h.EstadoNuevo).HasMaxLength(20).IsRequired();
        builder.Property(h => h.Origen).HasMaxLength(50).IsRequired();
        builder.Property(h => h.Detalle).HasMaxLength(2000);

        builder.HasOne<CargaArchivo>().WithMany().HasForeignKey(h => h.IdCarga).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(h => new { h.IdCarga, h.Fecha });
    }
}
