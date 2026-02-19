using System;
using System.Diagnostics.CodeAnalysis;
using Domain.Models;

namespace Infrastructure.Services;

public class TeacherServices
{
    List<Teacher> teachers = [];
    public List<Teacher> GetStudents()
    {
        return teachers;
    }
    public void AddTeacher(Teacher teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Firstname))
        {
            System.Console.WriteLine("Enter your name please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(teacher.LastName))
        {
            System.Console.WriteLine("Enter your last name please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(teacher.Position))
        {
            System.Console.WriteLine("Enter what you're going to teach please!");
            return;
        }
        teachers.Add(teacher);
        teacher.Id = teachers.Count +1;
    }
    public void UpdateTeacher(Teacher teacher)
    {
        foreach (var item in teachers)
        {
            if(item.Id == teacher.Id)
            {
                item.Firstname = teacher.Firstname;
                item.LastName = teacher.LastName;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach (var item in teachers)
        {
            if(item.Id == id)
            {
                teachers.Remove(item);
                return;
            }
        }
    }
}
