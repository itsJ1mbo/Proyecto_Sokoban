using DG.Tweening;

public interface ISnapshotable
{
    UndoManager.ObjectState GetCurrentState();
    void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration);
}
