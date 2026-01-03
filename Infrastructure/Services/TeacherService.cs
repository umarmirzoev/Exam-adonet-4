using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class TeacherService(AplicationDB context)

{
    public void AddTeacher(Teacher teacher)
    {
       string query = "Insert into Teacher(Fullname,Gender,Email,Phone) values ('@Fullname','@Gender','@Email','@Phone')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=teacher.Fullname,gender=teacher.Gender,email=teacher.Email,phone=teacher.Phone});


    }
    
    public string DeleteTeacher(int Teacher_id)
    {
     string query = $"delete from Teacher where id=@id";
    using var conn = context.Connection();
    conn.Open();
    var res = conn.Execute(query,new{id=Teacher_id});
    return res == 0 ? "Can not delete Teacher" : "Deleted successfully!"; 
    }
    
    public List<Teacher> GetTeacher()
    {
        using var conn = context.Connection();
        conn.Open();
        var query = "select * from Teacher";
        var res = conn.Query<Teacher>(query);
        return res.ToList();

    }

       public string UpdatedTeacher(int newTeacher_id, string newFullname, string newPhone)
    {
        string query = "Update Teacher set Fullname = @Fullname,Phone=@Phone where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{fullname=newFullname,phone=newPhone,id=newTeacher_id});
        return res == 0 ? "Couldn't update Teacher" : "Teacher was updated successfully";

    }

    
}