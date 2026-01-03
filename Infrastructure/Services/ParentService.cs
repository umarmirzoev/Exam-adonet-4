using Domain;
using Dapper;
using Npgsql;
namespace Infrastructure;
public class ParentService(AplicationDB context)

{
    public void AddParent(Parent parent)
    {
        string query = "Insert into Parent(Fullname,Email,Phone) values ('@Full_name','@Email','Phone')";
        using var conn = context.Connection();
        conn.Open();
        conn.Execute(query,new{name=parent.Fullname,email=parent.Email,phone=parent.Phone});

    }
   public string DeleteParent(int Parent_id)
    {
    string query = $"delete from Parent where id=@id";
    using var conn = context.Connection();
     conn.Open();
     var res = conn.Execute(query,new{id=Parent_id});
    return res == 0 ? "Can not delete Parent" : "Deleted successfully!"; 
    }
    
      public List<Parent> GetParent()
    {
        var query = "select * from Parent";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Query<Parent>(query);
        return res.ToList();


    }
         public string UpdatedParent(int newParent_id, int newFullname, string newEmail)
    {
        string query = "Update Parent set Fullname = @Fullname,Email=@Email where id =@id";
        using var conn = context.Connection();
        conn.Open();
        var res = conn.Execute(query,new{fullname=newFullname,email=newEmail,id=newParent_id});
        return res == 0 ? "Couldn't update Parent" : "Parent was updated successfully";

    }
    
}