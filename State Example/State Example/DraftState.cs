namespace State_Example;

public class DraftState : PostStateBase, IDeletable
{
    public void Publish() => post.ChangeState<PendingState>();
    public void Delete()
    {
        throw new NotImplementedException();
    }
}