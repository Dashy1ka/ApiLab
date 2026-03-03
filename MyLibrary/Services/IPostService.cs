using MyLibrary.Models; namespace MyLibrary.Services { public interface IPostService { Task<Post> GetPostAsync(int id); } }
