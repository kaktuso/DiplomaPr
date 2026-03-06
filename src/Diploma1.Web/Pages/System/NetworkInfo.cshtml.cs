using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Sockets;

[Authorize]
public class NetworkInfoModel : PageModel
{
    private readonly IConfiguration _configuration;

    public NetworkInfoModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public int Port { get; set; }
    public List<string> LocalIpv4Addresses { get; set; } = new();
    public List<string> AccessUrls { get; set; } = new();

    public void OnGet()
    {
        var preferredScheme = (_configuration["Networking:LanPreferredScheme"] ?? "http").ToLowerInvariant();
        var httpPort = _configuration.GetValue<int?>("Networking:Port") ?? 5171;
        var httpsPort = _configuration.GetValue<int?>("Networking:HttpsPort") ?? 7248;
        Port = preferredScheme == "https" ? httpsPort : httpPort;

        LocalIpv4Addresses = Dns.GetHostEntry(Dns.GetHostName())
            .AddressList
            .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
            .Select(a => a.ToString())
            .Distinct()
            .ToList();

        AccessUrls = LocalIpv4Addresses
            .Select(ip => $"{preferredScheme}://{ip}:{Port}")
            .ToList();
    }
}
