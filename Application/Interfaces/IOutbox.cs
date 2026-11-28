namespace Application.Interfaces
{
    public interface IOutbox
    {
        void Enqueue<T>( string key, T message ) where T : notnull;
    }
}