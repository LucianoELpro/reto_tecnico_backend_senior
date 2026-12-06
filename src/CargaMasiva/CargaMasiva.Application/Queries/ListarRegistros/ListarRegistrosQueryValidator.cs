using FluentValidation;

namespace CargaMasiva.Application.Queries.ListarRegistros;

public sealed class ListarRegistrosQueryValidator : AbstractValidator<ListarRegistrosQuery>
{
    public ListarRegistrosQueryValidator() => this.Paginacion(q => q.IdCarga, q => q.Pagina, q => q.Tamano);
}
