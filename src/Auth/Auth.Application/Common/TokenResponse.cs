namespace Auth.Application.Common;

public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiraEn);
