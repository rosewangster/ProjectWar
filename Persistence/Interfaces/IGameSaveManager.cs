using project_war.Models.Interfaces;

namespace project_war.Persistence.Interfaces
{
    /// <summary>
    /// Менеджер сохранений игры.
    /// </summary>
    public interface IGameSaveManager
    {
        /// <summary>
        /// Сохраняет текущее состояние двух армий, номер раунда и тип построения по указанному пути.
        /// </summary>
        /// <param name="army1">Первая армия.</param>
        /// <param name="army2">Вторая армия.</param>
        /// <param name="roundNumber">Текущий номер раунда боя.</param>
        /// <param name="formationType">Тип текущего построения (например, BridgeFormation / WideBridgeFormation / WallFormation).</param>
        /// <param name="filePath">Путь до файла сохранения.</param>
        void SaveGameState(IArmy army1, IArmy army2, int roundNumber, string formationType, string filePath);

        /// <summary>
        /// Загружает состояние армий, номер раунда и тип построения из файла.
        /// </summary>
        /// <param name="filePath">Путь до файла сохранения.</param>
        /// <returns>Кортеж, состоящий из двух восстановленных армий, номера раунда и типа построения.</returns>
        (IArmy army1, IArmy army2, int roundNumber, string formationType) LoadGameState(string filePath);

        /// <summary>
        /// Сериализует текущее состояние игры в строку (для снимков памяти).
        /// </summary>
        string SerializeGameState(IArmy army1, IArmy army2, int roundNumber, string formationType);

        /// <summary>
        /// Десериализует состояние игры из строки (для снимков памяти).
        /// </summary>
        (IArmy army1, IArmy army2, int roundNumber, string formationType) DeserializeGameState(string stateData);
    }
}