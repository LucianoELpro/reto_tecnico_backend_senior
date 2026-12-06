using BuildingBlocks.Application.Abstractions.Cqrs;
using Control.Application.Common;

namespace Control.Application.Queries.ObtenerCarga;

public sealed record ObtenerCargaQuery(long IdCarga, string Usuario) : IQuery<CargaDetalleDto>;
