namespace Domain;
public interface IClassService
{
    public void AddClass(Class @class);
    public string DeleteClass(int Class_id);
    public string UpdatedClass(int Class_id, string Section,string Class_name);
    public Class GetClass();
}