using BuildingBlocks.Application.Abstractions.Cqrs;
using Control.Application.Common;

namespace Control.Application.Commands.SubirCarga;

/// <param name="Contenido">Debe poder rebobinarse (CanSeek): se lee la firma y luego se sube.</param>
public sealed record SubirCargaCommand(string NombreArchivo, long TamanoBytes, Stream Contenido, string Usuario)
    : ICommand<CargaCreadaDto>;
