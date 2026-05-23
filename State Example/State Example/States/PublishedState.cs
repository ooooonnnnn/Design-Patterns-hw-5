namespace State_Example;

public class PublishedState : PostStateBase, IDeletable
{
    public PublishedState()
    {
        name = "Published";
    }

    public void Recall() => post.ChangeState<DraftState>();
    public void Delete() => post.ChangeState<DeletedState>();
}