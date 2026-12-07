using Auth.Domain.RefreshTokens;
using Auth.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    private const int LargoHash = 64;

    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_token");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).UseIdentityAlwaysColumn();

        builder.Property(t => t.TokenHash).HasMaxLength(LargoHash).IsRequired();
        builder.HasIndex(t => t.TokenHash).IsUnique();

        builder.Property(t => t.ReemplazadoPor).HasMaxLength(LargoHash);

        builder.HasIndex(t => t.FamiliaId);

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(t => t.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(t => t.FueRevocado);

        // Concurrencia optimista con la columna de sistema xmin de PostgreSQL:
        // si dos peticiones rotan el mismo token, el UPDATE de la segunda no encuentra la fila y falla. Lucho
        builder.Property<uint>("Version").IsRowVersion();
    }
}
