using Domain.Communication;

namespace Application.UseCases.Chats
{
    public interface IChatThreadRepository
    {
        void Add( ChatThread thread );
    }
}