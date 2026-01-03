using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class ClassroomService(AplicationDB context)

{
    public void AddClassroom(Classroom classroom)
    {
        string query = "Insert into Classrom(Capacity,Description,Room_Type) values ('@capacity','@description','@room_type')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{cap = classroom.Capacity,des=classroom.Description,rom=classroom.Room_Type});


    }

    public string? DeleteClassroom(int Classroom_id)
    {
    string query = $"delete from Classroom where id=@id";
    using var conn = context.Connection();
    conn.Open();
    var res =conn.Execute(query,new{id=Classroom_id});
    return res == 0 ? "Can not delete Classroom" : "Deleted successfully!"; 
    }

     
   
    public List<Classroom> GetClassroom()
    {
        var query = "select * from Classroom";
        using var conn = context.Connection();
        conn.Open();
        var res =conn.Query<Classroom>(query);
        return res.ToList();
        
    }

        public string UpdatedClassroom(int newClassroom_id, int newCapacity, string newDescription)
    {
        string query = "Update Classroom set capacity = @capacity,description=@description where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{capacity=newCapacity,description=newDescription,id=newClassroom_id});
        return res == 0 ? "Couldn't update Classroom" : "Classroom was updated successfully";

    }

    
}