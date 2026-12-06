using BuildingBlocks.Application.Abstractions.Cqrs;
using CargaMasiva.Application.Common;

namespace CargaMasiva.Application.Queries.ObtenerResumen;

public sealed record ObtenerResumenQuery(long IdCarga, string Usuario) : IQuery<ResumenDto>;
