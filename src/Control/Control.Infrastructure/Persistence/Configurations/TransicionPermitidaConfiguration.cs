using Control.Domain.Cargas;
using Control.Infrastructure.Persistence.Tablas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Control.Infrastructure.Persistence.Configurations;

/// <summary>La máquina de estados como datos: agregar una transición es agregar una fila, no tocar código.</summary>
internal sealed class TransicionPermitidaConfiguration : IEntityTypeConfiguration<TransicionPermitida>
{
    private static readonly (EstadoCarga Desde, EstadoCarga[] Hacia)[] Reglas =
    [
        (EstadoCarga.Pendiente, [EstadoCarga.EnProceso, EstadoCarga.Fallida]),
        (EstadoCarga.EnProceso, [EstadoCarga.Cargado, EstadoCarga.Rechazada, EstadoCarga.Bloqueada, EstadoCarga.Fallida]),
        (EstadoCarga.Cargado, [EstadoCarga.Finalizado, EstadoCarga.Fallida]),
        (EstadoCarga.Finalizado, [EstadoCarga.Notificado]),
    ];

    public void Configure(EntityTypeBuilder<TransicionPermitida> builder)
    {
        builder.ToTable("transicion_permitida");
        builder.HasKey(t => new { t.Desde, t.Hacia });
        builder.Property(t => t.Desde).HasMaxLength(20);
        builder.Property(t => t.Hacia).HasMaxLength(20);

        builder.HasData(Reglas.SelectMany(r => r.Hacia.Select(h => new TransicionPermitida(r.Desde.ToString(), h.ToString()))));
    }
}
