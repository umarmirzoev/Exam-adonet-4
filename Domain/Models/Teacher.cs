namespace Domain;
public class Teacher
{
    public int Id {get;set;}
    public string? Teacher_code {get;set;}
    public string? Fullname {get;set;}
    public string? Gender {get;set;}
    public DateTime Dob {get;set;}
    public string? Email {get;set;}
    public string? Phone {get;set;}
    public int School_id {get;set;}
    public int Stage {get;set;}
    public string? Section {get;set;}
    public int Is_active {get;set;}
    public DateTime Join_date {get;set;}
    public int Working_days {get;set;}
     public DateTime Created_at {get;set;}
    public DateTime Updated_at {get;set;}
}