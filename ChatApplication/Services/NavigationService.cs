using System;

namespace ChatApplication.Services;

public class NavigationService
{
    public IServiceProvider ServiceProvider { get; set; }

    public NavigationService(IServiceProvider serviceProvider)
    {
    }
}