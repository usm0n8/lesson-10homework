using System;
using Domain.Models;

namespace Infrastructure.Services;

public class StudentServices
{
    List<Student> students = [];
    public List<Student> GetStudents()
    {
        return students;
    }
    public void AddStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Firstname))
        {
            System.Console.WriteLine("Enter your name please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(student.LastName))
        {
            System.Console.WriteLine("Enter your last name please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(student.Address))
        {
            System.Console.WriteLine("Enter your adress please!");
            return;
        }
        students.Add(student);
        student.Id = students.Count +1;
    }
    public void UpdateStudent(Student student)
    {
        foreach (var item in students)
        {
            if(item.Id == student.Id)
            {
                item.Firstname = student.Firstname;
                item.LastName = student.LastName;
                item.Address = student.Address;
                item.BirthDate = student.BirthDate;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach (var item in students)
        {
            if(item.Id == id)
            {
                students.Remove(item);
            }
        }
    }

}
