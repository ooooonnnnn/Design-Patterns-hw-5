namespace State_Example;

public class PublishedState : PostStateBase, IDeletable
{
    public void Recall() => post.ChangeState<DraftState>();
    public void Delete()
    {
        throw new NotImplementedException();
    }
}