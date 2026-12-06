using FluentValidation;

namespace Control.Application.Queries.ListarCargas;

public sealed class ListarCargasQueryValidator : AbstractValidator<ListarCargasQuery>
{
    public ListarCargasQueryValidator()
    {
        RuleFor(q => q.Usuario).NotEmpty();
        RuleFor(q => q.Pagina).GreaterThanOrEqualTo(1);
        RuleFor(q => q.Tamano).InclusiveBetween(1, 100);
    }
}
