namespace Domain;
public interface ITeacherService
{
    public void AddTeacher(Teacher teacher);
    public string DeleteTeacher(int Teacher_id);
    public string UpdatedTeacher(int Teacher_id, string Fullname, string Gender,string Email);
    public Teacher GetTeacher();
}