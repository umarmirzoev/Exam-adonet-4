using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class Student_ParentService(AplicationDB context)

{
    public void AddClass_Student_Parent(Student_Parent student_Parent)
    {
        string query = "Insert into Student_Parent(Relashionship) values ('@Relashionship')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{rel=student_Parent.Relationship});

    }

    public string DeleteStudent_Parent(int Student_Parent_id)
    {
    string query = $"delete from Student_Parent where id=@id";
    using var conn = context.Connection();
     conn.Open();
     using var cmd = new NpgsqlCommand(query, conn);
     var res = conn.Execute(query,new{id=Student_Parent_id});
    return res == 0 ? "Can not delete Student_Parent" : "Deleted successfully!"; 


    }
    
    public List<Student_Parent> GetStudent_Parent()
    {
        var query = "select * from Student_Parent";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Query<Student_Parent>(query);
        return res.ToList();

    
    }
    public string UpdatedStudent_Parent(int newStudent_Parent_id, int newStudent_id, string newRelationship)
    {
        string query = "Update Student_parent set student_id = @student_id,relationship=@relashionship where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{student_id=newStudent_id,relashionship=newRelationship,id=newStudent_Parent_id});
        return res == 0 ? "Couldn't update Student_Parent" : "Student_Parent was updated successfully";

    }
}