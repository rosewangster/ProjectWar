namespace project_war.Engine.Interfaces
{
    /// <summary>
    /// Описывает доступ к глобальным настройкам игры.
    /// Этот интерфейс реализуется ConfigurationManager.
    /// </summary>
    public interface IConfigurationManager
    {
        bool IsDamageLoggingEnabled { get; }
        bool IsDeathBeepEnabled { get; }

        /// <summary>
        /// Папка для сохранений игры.
        /// </summary>
        string SavedGamesDirectory { get; }
    }
}