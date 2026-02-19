using System;

namespace Domain.Models;

public class Course
{
    public int Id;
    public string? Tittle;
    public string? Description;
    public decimal Fee;
    public bool HasDiscount;
    public void HasDiscount1()
    {
        HasDiscount = true;
    }
}
