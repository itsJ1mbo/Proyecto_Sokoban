public interface ISnapshotable
{
    GameManager.ObjectState GetCurrentState();
    void RestoreState(GameManager.ObjectState state, float duration);
}
