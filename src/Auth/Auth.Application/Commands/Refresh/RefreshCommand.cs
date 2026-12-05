using Auth.Application.Common;
using BuildingBlocks.Application.Abstractions.Cqrs;

namespace Auth.Application.Commands.Refresh;

public sealed record RefreshCommand(string RefreshToken) : ICommand<TokenResponse>;
