namespace Domain.Common
{
    /// <summary>
    /// Представляет базовый класс для доменной сущности (Entity) в терминах Domain-Driven Design (DDD).
    /// </summary>
    /// <typeparam name="TId">Тип уникального идентификатора сущности.</typeparam>
    public abstract class Entity<TId> : IEquatable<Entity<TId>>
        where TId : notnull
    {
        /// <summary>
        /// Получает уникальный идентификатор сущности.
        /// </summary>
        public TId Id { get; protected set; } = default!;

        /// <summary>
        /// Проверяет равенство текущей сущности с другой сущностью того же типа.
        /// </summary>
        /// <param name="other">Другая сущность для сравнения.</param>
        /// <returns>
        /// <see langword="true"/>, если сущности имеют одинаковый тип и идентификатор; в противном случае — <see langword="false"/>.
        /// </returns>
        public bool Equals( Entity<TId>? other )
        {
            if ( other is null )
            {
                return false;
            }

            if ( ReferenceEquals( this, other ) )
            {
                return true;
            }

            return GetType() == other.GetType() && Id.Equals( other.Id );
        }

        /// <summary>
        /// Проверяет равенство текущей сущности с произвольным объектом.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>
        /// <see langword="true"/>, если переданный объект является сущностью того же типа с тем же идентификатором; в противном случае — <see langword="false"/>.
        /// </returns>
        public override bool Equals( object? obj )
        {
            return Equals( obj as Entity<TId> );
        }

        /// <summary>
        /// Возвращает хэш-код сущности, вычисленный на основе её типа и идентификатора.
        /// </summary>
        /// <returns>Хэш-код, согласованный с логикой работы метода <see cref="Equals(object?)"/>.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine( GetType(), Id );
        }
    }
}