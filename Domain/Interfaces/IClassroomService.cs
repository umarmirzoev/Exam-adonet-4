namespace Domain;
public interface IClassroomService
{
    public void AddClassroom(Classroom classroom);
    public string DeleteClassroom(int Classroom_id);
    public string UpdatedClassroom(int Classroom_id, int Capacity,string Description);
    public Classroom GetClassroom();
}