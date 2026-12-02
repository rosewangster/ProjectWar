namespace project_war.UI.Interfaces
{
    /// <summary>
    /// Интерфейс отменяемой команды. 
    /// Предоставляет методы для отмены (Undo) и повтора (Redo) выполненного действия.
    /// </summary>
    public interface IUndoableCommand : ICommand
    {
        void Undo();
        void Redo();
    }
}
