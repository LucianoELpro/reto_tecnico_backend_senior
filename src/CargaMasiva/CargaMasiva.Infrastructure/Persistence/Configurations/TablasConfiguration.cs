using CargaMasiva.Infrastructure.Persistence.Tablas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaMasiva.Infrastructure.Persistence.Configurations;

internal sealed class CargaPeriodoConfiguration : IEntityTypeConfiguration<CargaPeriodo>
{
    public void Configure(EntityTypeBuilder<CargaPeriodo> builder)
    {
        builder.ToTable("carga_periodo", t => t.HasCheckConstraint("ck_carga_periodo_estado", "estado IN ('Activa', 'Confirmada', 'Liberada')"));
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).UseIdentityAlwaysColumn();
        builder.Property(p => p.Periodo).HasMaxLength(7).IsRequired();
        builder.Property(p => p.Estado).HasMaxLength(12).IsRequired();
        builder.HasIndex(p => p.IdCarga);

        // LA regla de concurrencia: como máximo una reserva viva (Activa o Confirmada) por periodo.
        // La garantiza la base de datos, aunque corran 10 réplicas a la vez.
        builder.HasIndex(p => p.Periodo)
            .IsUnique()
            .HasFilter("estado IN ('Activa', 'Confirmada')")
            .HasDatabaseName("ux_carga_periodo_periodo_vivo");
    }
}

internal sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("producto");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).UseIdentityAlwaysColumn();
        builder.Property(p => p.CodigoProducto).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Precio).HasPrecision(12, 2);
        builder.Property(p => p.Periodo).HasMaxLength(7).IsRequired();
        builder.HasIndex(p => p.CodigoProducto).IsUnique();
        builder.HasIndex(p => p.IdCarga);
    }
}

internal sealed class StagingFilaConfiguration : IEntityTypeConfiguration<StagingFila>
{
    public void Configure(EntityTypeBuilder<StagingFila> builder)
    {
        builder.ToTable("staging_fila");
        builder.HasKey(s => new { s.IdCarga, s.NumeroFila });
        builder.Property(s => s.Periodo).HasMaxLength(7).IsRequired();
        builder.Property(s => s.CodigoProducto).HasMaxLength(50).IsRequired();
        builder.Property(s => s.NombreProducto).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Precio).HasPrecision(12, 2);
    }
}

internal sealed class RegistroFallidoConfiguration : IEntityTypeConfiguration<RegistroFallido>
{
    public void Configure(EntityTypeBuilder<RegistroFallido> builder)
    {
        builder.ToTable("registro_fallido");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).UseIdentityAlwaysColumn();
        builder.Property(r => r.Motivo).HasMaxLength(500).IsRequired();
        builder.Property(r => r.Datos).HasColumnType("jsonb").IsRequired();
        // Una fila del archivo aparece como mucho una vez: repetir el proceso no duplica fallidos.
        builder.HasIndex(r => new { r.IdCarga, r.NumeroFila }).IsUnique();
    }
}

internal sealed class ResumenCargaConfiguration : IEntityTypeConfiguration<ResumenCarga>
{
    public void Configure(EntityTypeBuilder<ResumenCarga> builder)
    {
        builder.ToTable("resumen_carga");
        builder.HasKey(r => r.IdCarga);
        builder.Property(r => r.IdCarga).ValueGeneratedNever();
        builder.Property(r => r.Usuario).HasMaxLength(254).IsRequired();
    }
}
