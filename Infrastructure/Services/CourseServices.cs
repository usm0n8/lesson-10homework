using System;
using Domain.Models;

namespace Infrastructure.Services;

public class CourseServices
{
    List<Course> courses = [];
    public List<Course> GetCourses()
    {
        return courses;
    }
    public void AddCourse(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.Tittle))
        {
            System.Console.WriteLine("Enter your tittle please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(course.Description))
        {
            System.Console.WriteLine("Enter your description please!");
            return;
        }

        courses.Add(course);
        course.Id = courses.Count +1;
    }
    public void UpdatePost(Course course)
    {
        foreach (var item in courses)
        {
            if(item.Id == course.Id)
            {
                item.Tittle = course.Tittle;
                item.Description = course.Description;
                item.Fee = course.Fee;
                item.HasDiscount = course.HasDiscount;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach (var item in courses)
        {
            if(item.Id == id)
            {
                courses.Remove(item);
            }
        }
    }
}
