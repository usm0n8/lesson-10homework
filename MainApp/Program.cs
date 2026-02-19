using Domain.Models;
using Infrastructure.Services;

Student std1 = new();
std1.Firstname = "Usmon";
std1.LastName = "Gaziev";
std1.BirthDate = new DateTime(2008, 03, 13);
std1.Address = "Str. Shodmoni 89";

Student std2 = new();
std2.Firstname = "Manusr";
std2.LastName = "Saidov";
std2.BirthDate = new DateTime(2011, 12, 22);
std2.Address = "Str. Shodmoni 82";

Student std3 = new();
std3.Firstname = "Ibrohim";
std3.LastName = "Saidov";
std3.BirthDate = new DateTime(2008, 12, 15);
std3.Address = "Str. Shodmoni 82";

Student updatestud = new();
updatestud.Id = 3;
updatestud.Firstname = "Umar";
updatestud.LastName = "Ibragimov";
updatestud.Address = "Qayroqum";
updatestud.BirthDate = new DateTime(2008,12,15);


StudentServices list1 = new();
list1.AddStudent(std1);
list1.AddStudent(std2);
list1.UpdateStudent(updatestud);
list1.Delete(2);

foreach (var item in list1.GetStudents())
{
    System.Console.WriteLine(item.Firstname);
    System.Console.WriteLine(item.LastName);
    System.Console.WriteLine(item.Address);
    System.Console.WriteLine(item.BirthDate);
}

Teacher per1 = new();
per1.Firstname = "ali";
per1.LastName = "valiev";
per1.Position = "c# teacher";
per1.ExperienceAmount = 5;

Teacher per2 = new();
per1.Firstname = "vali";
per1.LastName = "aliev";
per1.Position = "python teacher";
per1.ExperienceAmount = 3;

Teacher per3 = new();
per1.Firstname = "test";
per1.LastName = "testov";
per1.Position = "JavaScript teacher";
per1.ExperienceAmount = 7;

TeacherServices teach1 = new();
teach1.AddTeacher(per1);
teach1.AddTeacher(per2);
teach1.AddTeacher(per3);
teach1.Delete(2);
foreach (var item in teach1.GetStudents())
{
    System.Console.WriteLine(item.Firstname);
    System.Console.WriteLine(item.LastName);
    System.Console.WriteLine(item.Position);
    System.Console.WriteLine(item.ExperienceAmount);
}

Course crs1 = new();
crs1.Tittle = "c#";
crs1.Description = "cursi backend";
crs1.Fee = 1500.00m;
crs1.HasDiscount1();

Course crs2 = new();
crs1.Tittle = "python";
crs1.Description = "cursi backend";
crs1.Fee = 1300.00m;

Course crs3 = new();
crs1.Tittle = "JavaScript";
crs1.Description = "cursi Frontend";
crs1.Fee = 1200.00m;

CourseServices ser1 = new();
ser1.AddCourse(crs1);
ser1.AddCourse(crs2);
ser1.AddCourse(crs3);

ser1.Delete(3);
foreach (var item in ser1.GetCourses())
{
    System.Console.WriteLine(item.Tittle);
    System.Console.WriteLine(item.Fee);
    System.Console.WriteLine(item.HasDiscount);
}
