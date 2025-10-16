using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace SampleAuthLibrary;

public class AuthLibraryHostingStartup : IHostingStartup
{
    public void Configure(IWebHostBuilder builder)
    {
        builder.ConfigureServices((Action<IServiceCollection>)delegate (IServiceCollection services)
        {
            services.AddSampleAuthLibrary();
        });
    }
}
