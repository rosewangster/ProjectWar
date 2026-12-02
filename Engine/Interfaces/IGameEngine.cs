using System;
using project_war.Models.Interfaces;

namespace project_war.Engine.Interfaces
{
    /// <summary>
    /// Главный игровой движок. Управляет состоянием игры,
    /// чередованием ходов и условием победы.
    /// </summary>
    public interface IGameEngine
    {
        /// <summary>
        /// Событие, срабатывающее когда игра заканчивается.
        /// Аргумент — победившая армия.
        /// </summary>
        event Action<IArmy> OnGameOver;

        /// <summary>
        /// Событие, срабатывающее когда наступает ничья.
        /// Аргумент — сообщение о ничье.
        /// </summary>
        event Action<string> OnDraw;

        /// <summary>
        /// Флаг, что игра завершена (одна из армий уничтожена).
        /// </summary>
        bool IsGameOver { get; }

        /// <summary>
        /// Флаг, что игра завершена ничьей.
        /// </summary>
        bool IsDraw { get; }

        /// <summary>
        /// Инициализирует игру с двумя армиями.
        /// Устанавливает начальное состояние, но НЕ запускает цикл.
        /// </summary>
        /// <param name="army1">Первая армия.</param>
        /// <param name="army2">Вторая армия.</param>
        void StartGame(IArmy army1, IArmy army2);

        /// <summary>
        /// Выполняет один ход игры: передаёт управление Battlefield
        /// и чередует атакующую/защищающуюся стороны.
        /// </summary>
        void PlayTurn();

        /// <summary>
        /// Возвращает текущее поле боя для подписки на события.
        /// </summary>
        IBattlefield? GetBattlefield();

        /// <summary>
        /// Возвращает текущее количество раундов без урона (для отображения в UI).
        /// </summary>
        int GetRoundsWithoutDamage();

        /// <summary>
        /// Возвращает максимальное количество раундов без урона до ничьи.
        /// </summary>
        int GetMaxRoundsWithoutDamage();
    }
}