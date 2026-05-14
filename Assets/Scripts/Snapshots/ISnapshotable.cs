using DG.Tweening;

public interface ISnapshotable
{
    GameManager.ObjectState GetCurrentState();
    void RestoreState(GameManager.ObjectState state, Sequence seq, float duration);
}
