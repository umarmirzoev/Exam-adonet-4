using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class SchoolService(AplicationDB context)

{
    public void AddSchool(School school)
    {
        string query = "Insert into School(School_title,Level_count) values ('@School_title','@Level_count')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{title=school.School_title,level=school.Level_count});

    }
     public string DeleteSchool(int School_id)
    {
    string query = $"delete from School where id=@id";
    using var conn = context.Connection();
     conn.Open();
     var res = conn.Execute(query,new{id=School_id});
    return res == 0 ? "Can not delete School" : "Deleted successfully!"; 
    }

      public List<School> GetSchool()
    {
        var query = "select * from School";
        using var conn = context.Connection();
        conn.Open();
        var res =conn.Query<School>(query);
        return res.ToList();
   

    }
        public string UpdatedSchool(int newSchool_id, string newScool_title, int newLevel_count)
    {
        string query = "Update School set School_title = @capacitSchool_title,Level_count=@Level_count where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{school_title=newScool_title,level_count=newLevel_count,id=newSchool_id});
        return res == 0 ? "Couldn't update School" : "School was updated successfully";

    }

    
}