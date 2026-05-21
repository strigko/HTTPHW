using System;
using System.Diagnostics;
using System.Text.Json;

namespace HTTPHW
{
    internal class Program
    {
        static async Task Main()
        {
            Console.Write("Search: ");
            string query = Console.ReadLine();

            string url = $"https://api.duckduckgo.com/?q={query}&format=json";

            using HttpClient client = new();
            string json = await client.GetStringAsync(url);

            using JsonDocument doc = JsonDocument.Parse(json);

            var related = doc.RootElement.GetProperty("RelatedTopics");

            int i = 1;

            foreach (var item in related.EnumerateArray())
            {
                if (item.TryGetProperty("Text", out var text) &&
                    item.TryGetProperty("FirstURL", out var link))
                {
                    Console.WriteLine($"{i++}. {text.GetString()}");
                    Console.WriteLine(link.GetString());
                    Console.WriteLine();

                    if (i > 10) break;
                }
            }
        }
    }
}
