namespace project_war.Engine.Interfaces
{
    /// <summary>
    /// Паттерн Наблюдатель — роль "Subject" (Издатель).
    /// Реализуется классом Battlefield.
    /// </summary>
    public interface IBattleSubject
    {
        /// <summary>
        /// Подписать наблюдателя на все боевые события.
        /// Повторная подписка одного и того же объекта игнорируется.
        /// </summary>
        void Subscribe(IBattleObserver observer);

        /// <summary>
        /// Отписать наблюдателя от всех боевых событий.
        /// </summary>
        void Unsubscribe(IBattleObserver observer);
    }
}
