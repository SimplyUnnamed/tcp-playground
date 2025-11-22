using System;
using ChatApplication.Models;
using ChatApplication.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace ChatApplication;

internal static class DependencyInjection
{

    private static void ConfigureDependencies(this IServiceCollection services)
    {
        services.AddSingleton<ServerConnectionDetails>();
        // View Models
        services.AddTransient<LoginWindowViewModel>();
    }


    /// <summary>
    /// Configure the Dependency Injection services for the application
    /// </summary>
    /// <returns></returns>
    public static IServiceProvider ConfigureServices()
    {
        var collection = new ServiceCollection();
        collection.ConfigureDependencies();
        return collection.BuildServiceProvider();
    }
}