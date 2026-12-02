using System;

namespace project_war.UI
{
    /// <summary>
    /// Контракт для пользовательского интерфейса.
    /// Реализация должна запускать блокирующий цикл ввода/отрисовки (Console).
    /// </summary>
    public interface IUserInterface : IDisposable
    {
        /// <summary>
        /// Запуск интерфейса. Блокирующий вызов — обрабатывает команды, рендерит состояние и подписывается на события движка.
        /// </summary>
        void Run();
    }
}