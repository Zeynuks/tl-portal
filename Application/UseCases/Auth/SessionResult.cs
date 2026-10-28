namespace Application.UseCases.Auth
{
    public sealed record SessionResult(
        string AccessToken,
        DateTime AccessExpiresAt,
        string RefreshToken,
        DateTime RefreshExpiresAt
    );
}