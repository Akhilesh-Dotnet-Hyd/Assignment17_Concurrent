using System.Diagnostics;

var urls = new List<string>
        {
            "https://www.rrbapply.gov.in/assets/forms/CEN_07_2025_UNDER_GRADUATE_POSTS.pdf",
            "https://github.com/asc-lab/dotnetcore-microservices-poc/blob/master/ChatService/hosting.json",
            "https://static.independent.co.uk/2023/11/15/17/15-bcd2ce2ebf3247c6947c8d69f1f0ee17.jpg"
        };
using var client = new HttpClient();
var stopwatch = Stopwatch.StartNew();
var downloadTasks = new List<Task>();
foreach (var url in urls)
{
    downloadTasks.Add(DownloadFileAsync(client, url));
}
await Task.WhenAll(downloadTasks);
Console.WriteLine($"\nAll downloads completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds.");

    

static async Task DownloadFileAsync(HttpClient client, string url)
{
    Console.WriteLine($"Downloading: {url}");
    var bytes = await client.GetByteArrayAsync(url);

    var fileName = Path.GetFileName(new Uri(url).LocalPath);
    if (string.IsNullOrWhiteSpace(fileName))
        fileName = $"file_{Guid.NewGuid()}.dat";

    var fullPath = Path.Combine(Environment.CurrentDirectory, fileName);
    await File.WriteAllBytesAsync(fullPath, bytes);

    Console.WriteLine($"Saved to {fullPath}");
}