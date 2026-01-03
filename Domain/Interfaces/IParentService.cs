namespace Domain;
public interface IParentService
{
    public void AddParent(Parent parent);
    public string DeleteParent(int Parent_id);
    public string UpdatedParent(int Parent_id, string Fullname,int Phone);
    public Parent GetParent();
}