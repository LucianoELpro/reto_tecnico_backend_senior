using Control.Domain.Cargas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Control.Infrastructure.Persistence.Configurations;

internal sealed class CargaArchivoConfiguration : IEntityTypeConfiguration<CargaArchivo>
{
    public void Configure(EntityTypeBuilder<CargaArchivo> builder)
    {
        var estados = string.Join(", ", Enum.GetNames<EstadoCarga>().Select(e => $"'{e}'"));
        builder.ToTable("carga_archivo", t => t.HasCheckConstraint("ck_carga_archivo_estado", $"estado IN ({estados})"));

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityAlwaysColumn();

        builder.Property(c => c.NombreArchivo).HasMaxLength(CargaArchivo.LargoMaximoNombre).IsRequired();
        builder.Property(c => c.Usuario).HasMaxLength(254).IsRequired();
        builder.Property(c => c.RutaArchivo).HasMaxLength(1024);

        builder.Property(c => c.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);
        builder.Property(c => c.FechaFin)
            .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);

        builder.HasIndex(c => new { c.Usuario, c.FechaRegistro }).IsDescending(false, true);
    }
}
