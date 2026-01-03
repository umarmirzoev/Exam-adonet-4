namespace Domain;
public interface IStudent_ParentService
{
    public void AddClass_Student_Parent(Student_Parent student_Parent);
    public string DeleteStudent_Parent(int Student_Parent);
    public string UpdatedStudent_Parent(int Student_Parent, int Relationship);
    public Student_Parent GetStudent_Parent();
}