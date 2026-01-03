using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class StudentService(AplicationDB context)

{
    public void AddStudent(Student student)
    {
        string query = "Insert into Student(Fullname,Gender,Email,Phone) values ('@Fullname','@Gender','@Email','@Phone')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=student.Fullname,gender=student.Gender,email=student.Email,phone=student.Phone});

    }

    public string DeleteStudent(int Student_id)
    {
     string query = $"delete from Student where id=@id";
     using var conn = context.Connection();
     conn.Open();
    var res =conn.Execute(query,new{id=Student_id}) ;
    return res == 0 ? "Can not delete Student" : "Deleted successfully!"; 
    }

    public List<Student> GetStudent()
    {
        var query = "select * from Student";
        using var conn = context.Connection();
        conn.Open();
        var res =conn.Query<Student>(query);
        return res.ToList();
      

    }

     public string UpdatedStudent(int newStudent_id, string newFullname, string newPhone)
    {
        string query = "Update Student set Fullname = @Fullname,Phone=@Phone where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{fullname=newFullname,phone=newPhone,id=newStudent_id});
        return res == 0 ? "Couldn't update Student" : "Student was updated successfully";

    }
}