using CommunityToolkit.Maui;

namespace DiSign;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitCamera();

        return builder.Build();
    }
}