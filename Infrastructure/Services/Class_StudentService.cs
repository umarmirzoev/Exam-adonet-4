using Domain;
using Npgsql;
using Dapper;
using System.Data;
using Npgsql.Internal;
namespace Infrastructure;
public class Class_StudentService(AplicationDB context)

{
    public void AddClass_Student(Class_Student class_Student)
    {
        string query = "Insert into Class_Student(id)  values (@id)";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{id = class_Student.Id});

    }
    public string? DeleteClass_Student(int Class_Student_id)
    {
    string query = $"delete from Class_Student where id=@id";
    using var conn = context.Connection();
    conn.Open();
    var res = conn.Execute(query,new{id = Class_Student_id});
    return res == 0 ? "Can not delete Class_student" : "Deleted successfully!"; 
    }
     

    public List<Class_Student> GetClass_Student()
    {
        var query = "select * from Class_Student";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Query<Class_Student>(query);
        return res.ToList();
    }



   





}