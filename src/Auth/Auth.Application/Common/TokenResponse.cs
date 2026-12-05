namespace Auth.Application.Common;

/// <summary><paramref name="ExpiraEn"/> es la expiración del access token.</summary>
public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTimeOffset ExpiraEn);
