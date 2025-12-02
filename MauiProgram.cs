using CetTodoApp.Data;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace CetTodoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

       
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddTransient<MainPage>();

       
        builder.Services.AddSingleton<CetTodoApp.Data.BoolToTextDecorationConverter>();
        builder.Services.AddSingleton<CetTodoApp.Data.OverdueToTextColorConverter>();
        builder.Services.AddSingleton<CetTodoApp.Data.OverdueToBorderColorConverter>();
        builder.Services.AddSingleton<CetTodoApp.Data.OverdueToBackgroundColorConverter>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}