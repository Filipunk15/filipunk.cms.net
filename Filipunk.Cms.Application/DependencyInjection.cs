using Filipunk.Cms.Application.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Filipunk.Cms.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IMarkdownService, MarkdownService>();
        return services;
    }
}
