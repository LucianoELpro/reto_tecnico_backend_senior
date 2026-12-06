using FluentValidation;

namespace CargaMasiva.Application.Queries;

/// <summary>Reglas comunes de las consultas paginadas.</summary>
internal static class PaginacionValidator
{
    public static void Paginacion<T>(this AbstractValidator<T> validador, Func<T, long> idCarga, Func<T, int> pagina, Func<T, int> tamano)
    {
        validador.RuleFor(q => idCarga(q)).GreaterThan(0).OverridePropertyName("IdCarga");
        validador.RuleFor(q => pagina(q)).GreaterThanOrEqualTo(1).OverridePropertyName("Pagina");
        validador.RuleFor(q => tamano(q)).InclusiveBetween(1, 100).OverridePropertyName("Tamano");
    }
}
