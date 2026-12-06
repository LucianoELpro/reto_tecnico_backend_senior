using Auth.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations;

internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuario");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).UseIdentityAlwaysColumn();

        builder.Property(u => u.Correo).HasMaxLength(254).IsRequired();
        builder.HasIndex(u => u.Correo).IsUnique();

        builder.Property(u => u.PasswordHash).IsRequired();

        // Columna text[] de PostgreSQL, leída y escrita a través del campo privado _permisos.
        builder.PrimitiveCollection(u => u.Permisos)
            .HasField("_permisos")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();
    }
}
