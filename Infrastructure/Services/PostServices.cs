using System;
using Domain.Models;

namespace Infrastructure.Services;

public class PostServices
{
    List<Post> posts = [];
    public List<Post> GetPosts()
    {
        return posts;
    }
    public void AddPost(Post post)
    {
        if (string.IsNullOrWhiteSpace(post.Tittle))
        {
            System.Console.WriteLine("Enter your tittle please!");
            return;
        }
        if (string.IsNullOrWhiteSpace(post.Description))
        {
            System.Console.WriteLine("Enter your description please!");
            return;
        }
        posts.Add(post);
        post.Id = posts.Count +1;
    }
    public void UpdatePost(Post post)
    {
        foreach (var item in posts)
        {
            if(item.Id == post.Id)
            {
                item.Tittle = post.Tittle;
                item.Description = post.Description;
                item.VoteAmount = post.VoteAmount;
                item.CreatedAt = post.CreatedAt;
                return;
            }
        }
    }
    public void Delete(int id)
    {
        foreach (var item in posts)
        {
            if(item.Id == id)
            {
                posts.Remove(item);
            }
        }
    }
}
