using Domain;
using Infrastructure;
namespace MyApp;

class Program
{
    static void Main(string[] args)
    {
        AplicationDB context = new AplicationDB();
        Class_StudentService class_StudentService = new Class_StudentService(context);
        ClassroomService classroomService = new ClassroomService(context);
        ClassService classService = new ClassService(context);
        ParentService parentService = new ParentService(context);
        SchoolService schoolService = new SchoolService(context);
        Student_ParentService student_ParentService = new Student_ParentService(context);
        StudentService studentService = new StudentService(context);
        SubjectService subjectService = new SubjectService(context);
        TeacherService teacherService = new TeacherService(context);




        while (true)
        {
            System.Console.WriteLine("Choose operation: ");
            System.Console.WriteLine(@"
            1-Add Classroom
            2 - Get all Classroom
            3 - Delete Classroom
            4 - Update Classroom
            5 - Add Class
            6 - Get all Class
            7 - Delete Class
            8 - Update Class
            9 - Add Parent
            10 - Get all Parent
            11 - Delete Parent
            12 - Update Parent
            13 - Add School
            14 - Get all School
            15 - Delete School
            16 - Update School
            17 - Add Student_Parent
            18 - Get all Student_Parent
            19 - Delete Student_Parent
            20 - Update Student_Parent
            21 - Add Student
            22 - Get all Student
            23 - Delete Student
            24 - Update Student
            25 - Add Subject
            26 - Get all Subject
            27 - Delete Subject
            28 - Update Subject
            29 - Add Teacher
            30 - Get all Teacher
            31 - Delete Teacher
            32 - Update Teacher
            33 - Add Class_Student
            34 - Get all Class_Student
            35 - Delete Class_Student"

            );
            var a = Console.ReadLine();
            switch (a)
            {

                case "1":
                    System.Console.WriteLine("Eneter Capacity: ");
                    var id = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine("Enter Description: ");
                    var des = Console.ReadLine();
                    System.Console.WriteLine("Enter Room_type");
                    var rom = Convert.ToInt32(Console.ReadLine());
                    var classroom1 = new Classroom() { Capacity = id, Description = des, Room_Type = rom };
                    classroomService.AddClassroom(classroom1);
                    break;
                case "2":
                    System.Console.WriteLine("All Classroom");
                    classroomService.GetClassroom();
                    break;
                case "3":
                    System.Console.WriteLine("enter id of Classroom that you want to delete: ");
                    var Id = Convert.ToInt32(Console.ReadLine());
                    System.Console.WriteLine((Id));
                    break;
                case "4":
                    Console.WriteLine("Enter Classroom Id: ");
                    int id1 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Capacity: ");
                    int capacity1 = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Description: ");
                    string? description = Console.ReadLine();
                    Console.WriteLine(
                        classroomService.UpdatedClassroom(id1, capacity1, description)
                    );
                    break;
                case "5":
                    Console.WriteLine("Enter Class Name: ");
                    string? cname = Console.ReadLine();
                    Console.WriteLine("Enter Section: ");
                    string? csection = Console.ReadLine();
                    var cls = new Class { Class_name = cname, Section = csection };
                    classService.AddClass(cls);
                    Console.WriteLine("Class added successfully");
                    break;
                case "6":
                    Console.WriteLine("All Class:");
                    classroomService.GetClassroom();
                    break;
                case "7":
                    Console.WriteLine("Enter Class Id to delete: ");
                    int delId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(classService.DeleteClass(delId));
                    break;
                case "8":
                    Console.WriteLine("Enter Class Id: ");
                    int updId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter new Class Name: ");
                    string? newName = Console.ReadLine();
                    Console.WriteLine("Enter new Section: ");
                    string? newSection = Console.ReadLine();
                    Console.WriteLine(classService.UpdatedClass(updId, newName, newSection));
                    break;
                case "9":
                    Console.WriteLine("Enter Fullname: ");
                    string? fullname = Console.ReadLine();
                    Console.WriteLine("Enter Email: ");
                    string? email = Console.ReadLine();
                    Console.WriteLine("Enter Phone: ");
                    string? phone = Console.ReadLine();
                    var parent = new Parent { Fullname = fullname, Email = email, Phone = phone };
                    parentService.AddParent(parent);
                    Console.WriteLine("Parent added successfully");
                    break;


                case "10":
                    Console.WriteLine("All Parents:");
                    parentService.GetParent();

                    break;
                case "11":
                    Console.WriteLine("Enter Parent Id to delete: ");
                    int delID = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(parentService.DeleteParent(delID));
                    break;

                case "12":
                    Console.WriteLine("Enter New Fullname: ");
                    string? newFullname = Console.ReadLine();
                    Console.WriteLine("Enter new Email: ");
                    string? newEmail = Console.ReadLine();
                    Console.WriteLine("Enter new Phone: ");
                    string? newPhone = Console.ReadLine();
                    Console.WriteLine(parentService.UpdatedParent(newFullname, newEmail, newPhone));
                    break;

                case "13":
                    Console.WriteLine("Enter School Title: ");
                    string? title = Console.ReadLine();
                    Console.WriteLine("Enter Level Count: ");
                    int level = Convert.ToInt32(Console.ReadLine());
                    var school = new School { School_title = title, Level_count = level };
                    schoolService.AddSchool(school);
                    Console.WriteLine("School added successfully");
                    break;
                case "14":
                    Console.WriteLine("All Schools:");
                    schoolService.GetSchool();
                    break;
                case "15":
                    Console.WriteLine("Enter School Id to delete: ");
                    int dElId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(schoolService.DeleteSchool(dElId));
                    break;
                case "16":
                    Console.WriteLine("Enter School Id: ");
                    int UpdId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New School Title: ");
                    string? newTitle = Console.ReadLine();
                    Console.WriteLine("Enter New Level Count: ");
                    int newLevel = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(schoolService.UpdatedSchool(UpdId, newTitle, newLevel));
                    break;

                case "17":
                    Console.WriteLine("Enter Student Id: ");
                    int studentId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Relationship: ");
                    string? rel1 = Console.ReadLine();
                    var sp = new Student_Parent { Student_id = studentId, Relationship = rel1 };
                    student_ParentService.AddClass_Student_Parent(sp);
                    Console.WriteLine("Student_Parent added successfully");
                    break;
                case "18":
                    Console.WriteLine("All Student_Parent:");
                    student_ParentService.GetStudent_Parent();
                    break;
                case "19":
                    Console.WriteLine("Enter Student_Parent Id to delete: ");
                    int deelId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(student_ParentService.DeleteStudent_Parent(deelId));
                    break;

                case "20":
                    Console.WriteLine("Enter Student_Parent Id: ");
                    int UupdId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Student Id: ");
                    int newStudentId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Relationship: ");
                    string? newRel = Console.ReadLine();
                    Console.WriteLine(student_ParentService.UpdatedStudent_Parent(UupdId, newStudentId, newRel));
                    break;
                case "21":
                    Console.WriteLine("Enter Fullname: ");
                    string? Fullname = Console.ReadLine();
                    Console.WriteLine("Enter Gender: ");
                    string? gender = Console.ReadLine();
                    Console.WriteLine("Enter Email: ");
                    string? eemail = Console.ReadLine();

                    Console.WriteLine("Enter Phone: ");
                    string? pphone = Console.ReadLine();
                    var student = new Student { Fullname = Fullname, Gender = gender, Email = eemail, Phone = pphone };
                    studentService.AddStudent(student);
                    Console.WriteLine("Student added successfully");
                    break;
                case "22":
                    Console.WriteLine("All Students:");
                    studentService.GetStudent();
                    break;
                case "23":
                    Console.WriteLine("Enter Student Id to delete: ");
                    int DdelId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(studentService.DeleteStudent(DdelId));
                    break;
                case "24":
                    Console.WriteLine("Enter Student Id: ");
                    int updIDd = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Fullname: ");
                    string? newFfullname = Console.ReadLine();
                    Console.WriteLine("Enter New Phone: ");
                    string? newPphone = Console.ReadLine();

                    Console.WriteLine(studentService.UpdatedStudent(updIDd, newFfullname, newPphone));
                    break;
                case "25":
                    Console.WriteLine("Enter Subject Title: ");
                    string? Ttitle = Console.ReadLine();
                    Console.WriteLine("Enter Stage: ");
                    int stage = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Term: ");
                    string? Tterm = Console.ReadLine();
                    var subject = new Subject { Title = Ttitle, Stage = stage, Term = Tterm };
                    subjectService.AddSubject(subject);
                    Console.WriteLine("Subject added successfully");
                    break;
                case "26":
                    Console.WriteLine("All Subjects:");
                    subjectService.GetSubject();
                    break;
                case "27":
                    Console.WriteLine("Enter Subject Id to delete: ");
                    int delIid = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(subjectService.DeleteSubject(delIid));
                    break;
                case "28":
                    Console.WriteLine("Enter Subject Id: ");
                    int updIid = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Stage: ");
                    int newStage = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Title: ");
                    string? newtTitle = Console.ReadLine();
                    Console.WriteLine(subjectService.UpdatedSubject(updIid, newStage, newtTitle));
                    break;
                case "29":
                    Console.WriteLine("Enter Fullname: ");
                    string? fuullname = Console.ReadLine();
                    Console.WriteLine("Enter Gender: ");
                    string? geender = Console.ReadLine();
                    Console.WriteLine("Enter Email: ");
                    string? emaail = Console.ReadLine();
                    Console.WriteLine("Enter Phone: ");
                    string? phoone = Console.ReadLine();
                    var teacher = new Teacher { Fullname = fuullname, Gender = geender, Email = emaail, Phone = phoone };
                    teacherService.AddTeacher(teacher);
                    Console.WriteLine("Teacher added successfully");
                    break;
                case "30":
                    Console.WriteLine("All Teachers:");
                    teacherService.GetTeacher();
                    break;
                case "31":
                    Console.WriteLine("Enter Teacher Id to delete: ");
                    int delIdd = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(teacherService.DeleteTeacher(delIdd));
                    break;
                case "32":
                    Console.WriteLine("Enter Teacher Id: ");
                    int updIde = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter New Fullname: ");
                    string? newFullnamee = Console.ReadLine();
                    Console.WriteLine("Enter New Phone: ");
                    string? newPhonee = Console.ReadLine();
                    Console.WriteLine(teacherService.UpdatedTeacher(updIde, newFullnamee, newPhonee));
                    break;
                case "33":
                    Console.WriteLine("Enter Class_Student Id: ");
                    int idd = Convert.ToInt32(Console.ReadLine());
                    var cs = new Class_Student { Id = idd };
                    class_StudentService.AddClass_Student(cs);
                    Console.WriteLine("Class_Student added successfully");
                    break;
                case "34":
                    Console.WriteLine("All Class_Student records:");
                    class_StudentService.GetClass_Student();
                    break;
                case "35":
                    Console.WriteLine("Enter Class_Student Id to delete: ");
                    int dellId = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(class_StudentService.DeleteClass_Student(dellId));
                    break;



            }
        }
    }
}







