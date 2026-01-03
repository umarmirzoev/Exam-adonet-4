namespace Domain;
public interface ISchoolService
{
    public void AddSchool(School school);
    public string DeleteSchool(int School_id);
    public string UpdatedSchool(int School_id, int Level_count,string School_title);
    public School GetSchool();
}