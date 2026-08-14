using System.Text.Json;
using System.Text.Json.Serialization;

namespace JobListingsApp;

public class JobListing
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("postedDate")]
    public string PostedDate { get; set; } = "";

    [JsonPropertyName("companyName")]
    public string CompanyName { get; set; } = "";

    [JsonPropertyName("applicationsCount")]
    public string ApplicationsCount { get; set; } = "";
}

public static class Program
{
    public static void Main(string[] args)
    {
        // Default path is jobs.json next to the executable, but a path can be passed as the first argument.
        string filePath = args.Length > 0 ? args[0] : "jobs.json";

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            Console.WriteLine("Pass the path to your JSON file as an argument, e.g. dotnet run -- data.json");
            return;
        }

        string jsonText = File.ReadAllText(filePath);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<JobListing>? jobs;
        try
        {
            jobs = JsonSerializer.Deserialize<List<JobListing>>(jsonText, options);
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Failed to parse JSON: {ex.Message}");
            return;
        }

        if (jobs is null || jobs.Count == 0)
        {
            Console.WriteLine("No job listings found in the file.");
            return;
        }

        PrintTable(jobs);
    }

    private static void PrintTable(List<JobListing> jobs)
    {
        // Column widths, tuned for readability. URL and CompanyUrl are truncated to keep the table on screen.
        const int urlWidth = 55;
        const int dateWidth = 12;
        const int companyNameWidth = 20;
        const int applicantsWidth = 16;

        string header = string.Format(
            "{0,-" + urlWidth + "} {1,-" + dateWidth + "} {2,-" + companyNameWidth + "} {3,-" + applicantsWidth + "}",
            "Url", "Posted Date", "Company Name", "Applications");

        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (var job in jobs)
        {
            string postedDate = FormatDate(job.PostedDate);

            Console.WriteLine(string.Format(
                "{0,-" + urlWidth + "} {1,-" + dateWidth + "} {2,-" + companyNameWidth + "} {3,-" + applicantsWidth + "}",
                Truncate(job.Url, urlWidth),
                postedDate,
                Truncate(job.CompanyName, companyNameWidth),
                job.ApplicationsCount));
        }
    }

    private static string FormatDate(string rawDate)
    {
        if (DateTime.TryParse(rawDate, out DateTime parsed))
        {
            return parsed.ToString("yyyy-MM-dd");
        }
        return rawDate;
    }

    private static string Truncate(string value, int maxWidth)
    {
        if (string.IsNullOrEmpty(value)) return value;
        return value.Length <= maxWidth ? value : value.Substring(0, maxWidth - 3) + "...";
    }
}