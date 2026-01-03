using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class ClassService(AplicationDB context)
{
    public void AddClass(Class @class)
    {
        string query = "Insert into Class(Class_name,Section) values ('@Class_name','@Section')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=@class.Class_name,sec=@class.Section});

    }
    public string DeleteClass(int Class_id)
    {
     string query = $"delete from Class where id=@id";
    using var conn = context.Connection();
    conn.Open();
     var res = conn.Execute(query,new{id=Class_id});
    return res == 0 ? "Can not delete Class" : "Deleted successfully!"; 
    }

  public List<Class> GetClass()
    {
        var query = "select * from Class";
        using var conn = context.Connection();
        conn.Open();
        var res =conn.Query<Class>(query);
        return res.ToList();
    }
        

      public string UpdatedClass(int newClass_id, string newClass_name, string newSection)
    {
        string query = "Update Class set class_name = @class_name,Section=@Section where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{class_name=newClass_name,section=newSection,id=newClass_id});
        return res == 0 ? "Couldn't update Class" : "Class was updated successfully";

    }
}
