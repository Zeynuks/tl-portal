namespace Domain.Common
{
    public interface ITrackable
    {
        DateTime CreatedAt { get; }
        DateTime? UpdatedAt { get; }
    }
}