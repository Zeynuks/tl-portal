using Domain.Common;

namespace Domain.Communication
{
    public sealed class ChatThread
    {
        public Guid ApplicationId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private ChatThread(
            Guid applicationId,
            DateTime createdAt
        )
        {
            ApplicationId = applicationId;
            CreatedAt = createdAt;
        }

        private readonly List<ChatParticipant> _participants = [ ];

        public IReadOnlyCollection<ChatParticipant> Participants => _participants.AsReadOnly();

        public static Result<ChatThread> Create(
            Guid applicationId,
            Guid candidateId,
            Guid recruiterId,
            Guid mentorId,
            DateTime now
        )
        {
            Guid[] accounts = [ candidateId, recruiterId, mentorId ];
            if ( accounts.Contains( Guid.Empty ) || accounts.Distinct().Count() != accounts.Length )
            {
                return Result.Failure<ChatThread>( "Для чата нужны три разных участника." );
            }

            ChatThread thread = new( applicationId, now );
            thread._participants.AddRange( accounts.Select( accountId =>
                new ChatParticipant( applicationId, accountId, now ) ) );

            return Result<ChatThread>.Success( thread );
        }

        public Result MarkRead( Guid accountId, ChatMessage message )
        {
            ChatParticipant? participant =
                _participants.Find( item => item.AccountId == accountId && item.LeftAt is null );
            if ( participant is null || message.ApplicationId != ApplicationId )
            {
                return Result.Failure( "Сообщение недоступно участнику чата." );
            }

            participant.MarkRead( message.SentAt );

            return Result.Success();
        }

        public Result<ChatMessage> Send( Guid authorAccountId, string? body, IEnumerable<Guid> fileIds, DateTime now )
        {
            if ( !_participants.Any( participant =>
                    participant.AccountId == authorAccountId && participant.LeftAt is null ) )
            {
                return Result.Failure<ChatMessage>( "Автор должен быть действующим участником чата." );
            }

            Guid[] attachments = fileIds.Distinct().ToArray();
            if ( attachments.Contains( Guid.Empty ) ||
                 ( string.IsNullOrWhiteSpace( body ) && attachments.Length == 0 ) )
            {
                return Result.Failure<ChatMessage>( "Укажите текст сообщения или вложение." );
            }

            ChatMessage message = ChatMessage.Create( ApplicationId, authorAccountId, body, now, attachments );

            return Result<ChatMessage>.Success( message );
        }
    }
}