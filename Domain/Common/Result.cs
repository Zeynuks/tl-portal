namespace Domain.Common
{
    /// <summary>
    /// Представляет результат выполнения операции.
    /// Позволяет обрабатывать ошибки как часть бизнес-логики без использования дорогостоящих исключений (exceptions).
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Указывает, что операция завершилась успешно.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Указывает, что в процессе выполнения операции произошла ошибка.
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Содержит описание ошибки, если операция завершилась неудачно.
        /// Для успешных операций возвращает пустую строку.
        /// </summary>
        public string Error { get; }

        /// <summary>
        /// Базовый конструктор для инициализации результата операции.
        /// </summary>
        /// <param name="isSuccess">Флаг успешности операции.</param>
        /// <param name="error">Сообщение об ошибке (передается только при <paramref name="isSuccess"/> = false).</param>
        protected Result( bool isSuccess, string error )
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        /// <summary>
        /// Возвращает успешный результат выполнения операции, не содержащий данных.
        /// </summary>
        public static Result Success()
        {
            return new Result( true, string.Empty );
        }

        /// <summary>
        /// Возвращает неуспешный результат с описанием произошедшей ошибки.
        /// </summary>
        /// <param name="error">Понятное пользователю или логам описание ошибки.</param>
        public static Result Failure( string error )
        {
            return new Result( false, error );
        }

        /// <summary>
        /// Возвращает неуспешный результат для операции, которая должна была вернуть данные типа <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Тип ожидаемых данных.</typeparam>
        /// <param name="error">Понятное описание ошибки.</param>
        public static Result<T> Failure<T>( string error )
        {
            return Result<T>.Failure( error );
        }
    }

    /// <summary>
    /// Представляет результат выполнения операции, которая в случае успеха возвращает данные типа <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Тип возвращаемого значения.</typeparam>
    public class Result<T> : Result
    {
        private readonly T? _value;

        /// <summary>
        /// Возвращает полученное в результате операции значение.
        /// </summary>
        /// <returns>Значение типа <typeparamref name="T"/>.</returns>
        /// <exception cref="InvalidOperationException">Вызывается, если совершена попытка получить значение у неуспешного результата.</exception>
        public T Value()
        {
            return !IsSuccess
                ? throw new InvalidOperationException( "Невозможно получить значение: операция завершилась ошибкой." )
                : _value!;
        }

        private Result( T value, bool isSuccess, string error ) : base( isSuccess, error )
        {
            _value = value;
        }

        /// <summary>
        /// Возвращает успешный результат, содержащий выполненные данные.
        /// </summary>
        /// <param name="value">Данные, полученные в ходе успешного выполнения операции.</param>
        public static Result<T> Success( T value )
        {
            return new Result<T>( value, true, string.Empty );
        }

        /// <summary>
        /// Возвращает неуспешный результат с описанием ошибки для операции, возвращающей тип <typeparamref name="T"/>.
        /// </summary>
        /// <param name="error">Понятное описание ошибки.</param>
        public static new Result<T> Failure( string error )
        {
            return new Result<T>( default!, false, error );
        }
    }
}