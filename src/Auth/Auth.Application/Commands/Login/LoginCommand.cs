using Auth.Application.Common;
using BuildingBlocks.Application.Abstractions.Cqrs;

namespace Auth.Application.Commands.Login;

public sealed record LoginCommand(string Correo, string Password) : ICommand<TokenResponse>;
