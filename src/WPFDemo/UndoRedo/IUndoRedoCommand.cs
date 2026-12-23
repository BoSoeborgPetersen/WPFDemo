namespace WPFDemo.UndoRedo;

public interface IUndoRedoCommand
{
    void Do();
    void Undo();
}
