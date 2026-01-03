namespace Domain;
public interface IStudentService
{
    public void AddStudent(Student student);
    public string DeleteStudent(int Student_id);
    public string UpdatedStudent(int Student_id, string Fullname, string Phone, string Email);
    public Student  GetStudent();
}