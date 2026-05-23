namespace State_Example;

public class DraftState : PostStateBase, IDeletable
{
    public DraftState()
    {
        name = "Draft";
    }

    public void Publish() => post.ChangeState<PendingState>();
    public void Delete() => post.ChangeState<DeletedState>();
}