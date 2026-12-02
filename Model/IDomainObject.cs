namespace Model
{
    /// <summary>
    /// Базовый интерфейс для всех сущностей. Требует наличия уникального идентификатора.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор сущности.
        /// </summary>
        int ID { get; set; }
    }
}