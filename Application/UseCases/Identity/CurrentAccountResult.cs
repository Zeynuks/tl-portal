namespace Application.UseCases.Identity
{
    public sealed record CurrentAccountResult(
        Guid AccountId,
        string DisplayName,
        string[] Roles,
        string[] Permissions
    );
}