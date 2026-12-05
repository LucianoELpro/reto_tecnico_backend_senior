namespace Auth.Application.Abstractions.Security;

public sealed record TokenAcceso(string Valor, DateTimeOffset ExpiraEn);
