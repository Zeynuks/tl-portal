namespace Domain.Common
{
    /// <summary>
    /// Представляет корень агрегата.
    /// Является единственной точкой входа для изменения состояния агрегата и определяет границу его согласованности.
    /// </summary>
    /// <typeparam name="TId">Тип идентификатора агрегата.</typeparam>
    public abstract class AggregateRoot<TId> : Entity<TId>, ITrackable
        where TId : notnull
    {
        private readonly List<IDomainEvent> _domainEvents = [ ];

        /// <summary>
        /// Возвращает доступный только для чтения список доменных событий, возникших в процессе работы с агрегатом.
        /// </summary>
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>Момент создания записи (UTC) — проставляется автоматически в UnitOfWork.CommitAsync, не доменным кодом.</summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>Момент последнего изменения записи (UTC) — проставляется автоматически в UnitOfWork.CommitAsync при каждом сохранении.</summary>
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>
        /// Регистрирует новое доменное событие в агрегате.
        /// </summary>
        /// <param name="domainEvent">Доменное событие, описывающее произошедший факт изменения состояния.</param>
        protected void RaiseDomainEvent( IDomainEvent domainEvent )
        {
            _domainEvents.Add( domainEvent );
        }

        /// <summary>
        /// Очищает список накопленных доменных событий.
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}