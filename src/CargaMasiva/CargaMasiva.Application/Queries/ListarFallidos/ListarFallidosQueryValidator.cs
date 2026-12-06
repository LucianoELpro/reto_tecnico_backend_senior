using FluentValidation;

namespace CargaMasiva.Application.Queries.ListarFallidos;

public sealed class ListarFallidosQueryValidator : AbstractValidator<ListarFallidosQuery>
{
    public ListarFallidosQueryValidator() => this.Paginacion(q => q.IdCarga, q => q.Pagina, q => q.Tamano);
}
