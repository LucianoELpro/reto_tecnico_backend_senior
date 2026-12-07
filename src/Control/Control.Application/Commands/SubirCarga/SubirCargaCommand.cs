using BuildingBlocks.Application.Abstractions.Cqrs;
using Control.Application.Common;

namespace Control.Application.Commands.SubirCarga;

public sealed record SubirCargaCommand(string NombreArchivo, long TamanoBytes, Stream Contenido, string Usuario)
    : ICommand<CargaCreadaDto>;
