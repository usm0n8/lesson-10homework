using System;

namespace Domain.Models;

public class Post
{
    public int Id;
    public string? Tittle;
    public string? Description;
    public int VoteAmount;
    public DateTime CreatedAt;
}
