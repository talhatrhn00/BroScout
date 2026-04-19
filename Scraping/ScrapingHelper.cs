using System.Net;
using System.Text.RegularExpressions;

namespace BroScout.Scraping;

public static class ScrapingHelper
{
    private static readonly HttpClient _httpClient;
    private static readonly string[] UserAgents = new[]
    {
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/119.0.0.0 Safari/537.36",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0",
        "Mozilla/5.0 (Macintosh; Intel Mac OS X 14_1) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Safari/605.1.15"
    };

    private static int _uaIndex = 0;

    static ScrapingHelper()
    {
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 5
        };
        _httpClient = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public static async Task<string?> GetPageHtmlAsync(string url)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("User-Agent", GetNextUserAgent());
            request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
            request.Headers.Add("Accept-Language", "en-US,en;q=0.5");
            request.Headers.Add("Accept-Encoding", "gzip, deflate");
            request.Headers.Add("Connection", "keep-alive");

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"HTTP Error: {ex.Message}");
            return null;
        }
    }

    public static async Task<byte[]?> DownloadImageAsync(string imageUrl)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, imageUrl);
            request.Headers.Add("User-Agent", GetNextUserAgent());
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
        catch
        {
            return null;
        }
    }

    public static async Task RateLimitDelay()
    {
        // Wait 1-3 seconds between requests to be respectful
        var random = new Random();
        await Task.Delay(random.Next(1000, 3000));
    }

    private static string GetNextUserAgent()
    {
        var ua = UserAgents[_uaIndex % UserAgents.Length];
        _uaIndex++;
        return ua;
    }

    public static string CleanText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        // Decode HTML entities (&nbsp; &amp; &#160; etc.)
        var decoded = WebUtility.HtmlDecode(text);
        // Remove newlines, tabs, carriage returns
        decoded = decoded.Replace("\n", " ").Replace("\r", "").Replace("\t", " ");
        // Replace non-breaking spaces (char 160) with normal space
        decoded = decoded.Replace('\u00A0', ' ');
        // Collapse multiple spaces into one
        decoded = Regex.Replace(decoded, @"\s{2,}", " ");
        return decoded.Trim();
    }
}
