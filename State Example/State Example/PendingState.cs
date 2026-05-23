namespace State_Example;

public class PendingState : PostStateBase, IDeletable
{
    public void Deny() => post.ChangeState<DraftState>();

    public void Approve() => post.ChangeState<PublishedState>();
    public void Delete()
    {
        throw new NotImplementedException();
    }
}