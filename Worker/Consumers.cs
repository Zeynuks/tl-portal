using Application.Interfaces;
using Contracts.Outbox;
using MassTransit;

namespace Worker
{
    internal sealed class AdvancementConsumer( Inbox inbox, AdvancementEmail email )
        : IConsumer<SendCandidateAdvancementEmailV1>
    {
        public Task Consume( ConsumeContext<SendCandidateAdvancementEmailV1> context )
        {
            return inbox.ExecuteAsync( QueueNames.Advancement,
                context.MessageId ?? throw new InvalidOperationException( "MessageId is required." ),
                token => email.SendAsync( context.Message, token ), context.CancellationToken );
        }
    }

    internal sealed class DeletionConsumer( Inbox inbox, IFileObjectStorage storage ) : IConsumer<DeleteStoredObjectV1>
    {
        public Task Consume( ConsumeContext<DeleteStoredObjectV1> context )
        {
            return inbox.ExecuteAsync( QueueNames.Deletion,
                context.MessageId ?? throw new InvalidOperationException( "MessageId is required." ),
                token => storage.DeleteAsync( context.Message.StorageKey, token ), context.CancellationToken );
        }
    }
}