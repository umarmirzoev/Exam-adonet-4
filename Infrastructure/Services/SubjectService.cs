using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class SubjectService(AplicationDB context)

{
    public void AddSubject(Subject subject)
    {
        string query = "Insert into Subject(Title,Stage,Term) values ('@Title','@Stage','Term')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{title=subject.Title,stage=subject.Stage,Term=subject.Term});

    }

     public string DeleteSubject(int Subject_id)
    {
    string query = $"delete from Subject where id=@id";
    using var conn = context.Connection();
    conn.Open();
     var res = conn.Execute(query,new{id=Subject_id});
    return res == 0 ? "Can not delete Subjectt" : "Deleted successfully!"; 
    
    }
   
        public List<Subject> GetSubject()
    {
        var query = "select * from Subject";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Query<Subject>(query);
        return res.ToList();
      

    }

         public string UpdatedSubject(int newSubject_id, int newStage, string newTitle)
    {
        string query = "Update Subject set stage = @stage,title=@title where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{stage=newStage,title=newTitle,id=newSubject_id});
        return res == 0 ? "Couldn't update Subject" : "Subject was updated successfully";

    }
    
}