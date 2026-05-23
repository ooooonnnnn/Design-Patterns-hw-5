namespace State_Example;

public class PendingState : PostStateBase, IDeletable
{
    public PendingState()
    {
        name = "Pending Approval";
    }

    public void Deny() => post.ChangeState<DraftState>();

    public void Approve() => post.ChangeState<PublishedState>();
    public void Delete() => post.ChangeState<DeletedState>();
}