using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyLibrary.Services;

namespace MyApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices(services =>
                {
                    services.AddHttpClient<IPostService, PostService>(client =>
                    {
                        client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
                        client.Timeout = TimeSpan.FromSeconds(10);
                    });
                })
                .Build();

            var postService = host.Services.GetRequiredService<IPostService>();

            Console.Write("Введи номер поста: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    var post = await postService.GetPostAsync(id);
                    Console.WriteLine($"\nЗаголовок: {post.Title}");
                    Console.WriteLine($"Текст: {post.Body}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Нужно ввести число");
            }

            Console.ReadKey();
        }
    }
}