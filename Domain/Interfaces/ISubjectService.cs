namespace Domain;
public interface ISublectService
{
    public void AddSubject(Subject subject);
    public string DeleteSubject(int Subject_id);
    public string UpdatedSubject(int Subject_id, int Stage,string Title);
    public Subject GetSubject();
}