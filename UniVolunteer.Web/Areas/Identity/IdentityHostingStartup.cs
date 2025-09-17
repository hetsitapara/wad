using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

[assembly: HostingStartup(typeof(UniVolunteer.Web.Areas.Identity.IdentityHostingStartup))]
namespace UniVolunteer.Web.Areas.Identity
{
    // Registers Razor Pages for Identity UI
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) =>
            {
                services.AddRazorPages();
            });
        }
    }
}


