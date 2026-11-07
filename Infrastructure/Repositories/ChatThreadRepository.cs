using Application.UseCases.Chats;
using Domain.Communication;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal sealed class ChatThreadRepository( TlPortalDbContext db ) : IChatThreadRepository
    {
        public void Add( ChatThread thread )
        {
            db.ChatThreads.Add( thread );
        }
    }
}