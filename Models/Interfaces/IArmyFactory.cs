using System;
using System.Collections.Generic;

namespace project_war.Models.Interfaces
{
    /// <summary>
    /// Фабрика для создания армий.
    /// Теперь является частью доменной модели, так как описывает способ
    /// построения армий на уровне предметной области (а не инфраструктуры).
    /// </summary>
    public interface IArmyFactory
    {
        /// <summary>
        /// Создает армию случайным образом, закупая случайных юнитов, пока не кончится бюджет.
        /// </summary>
        /// <param name="maxCost">Лимит очков/монет на закупку.</param>
        /// <returns>Случайно сгенерированная армия.</returns>
        IArmy CreateRandomArmy(int maxCost);

        /// <summary>
        /// Создает армию вручную на основе переданного списка юнитов.
        /// Фабрика должна проверить, не превышает ли итоговая стоимость всех юнитов лимит maxCost.
        /// Если превышает, фабрика должна выбросить исключение.
        /// </summary>
        /// <param name="unitCounts">Словарь: Тип юнита (например, typeof(Archer)) -> Количество для покупки.</param>
        /// <param name="maxCost">Лимит очков/монет на закупку.</param>
        /// <returns>Армия, собранная по списку.</returns>
        IArmy CreateManualArmy(Dictionary<Type, int> unitCounts, int maxCost);

        /// <summary>
        /// Создает пустую армию. Полезно для восстановления сохраненного состояния.
        /// </summary>
        /// <param name="name">Название армии.</param>
        /// <returns>Пустая армия под управлением конкретной реализации модели.</returns>
        IArmy CreateEmptyArmy(string name);
    }
}

