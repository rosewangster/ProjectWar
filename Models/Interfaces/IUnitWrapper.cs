namespace project_war.Models.Interfaces
{
    /// <summary>
    /// Интерфейс для прокси-классов, позволяющий получить доступ к внутреннему юниту.
    /// Используется для извлечения реального типа юнита (например, для корректного отображения в UI).
    /// </summary>
    public interface IUnitWrapper : IUnit
    {
        /// <summary>
        /// Возвращает юнита, который обернут данным прокси (или декоратором).
        /// </summary>
        IUnit InnerUnit { get; }
    }
}
