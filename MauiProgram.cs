using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using UniTrack.UniData;
using UniTrack.ViewModelsDir;
using UniTrack.View;  // ← IMPORTANT: Add this using

namespace UniTrack
{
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

            // Database
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "unittrack.db3");
            builder.Services.AddSingleton<DatabaseContext>(new DatabaseContext(dbPath));

            // Repositories
            builder.Services.AddSingleton<AssignmentRepository>();

            // ViewModels
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<AddAssignmentViewModel>();
            builder.Services.AddTransient<AssignmentDetailViewModel>();

            // Views (Pages) - REGISTER ALL PAGES HERE
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddAssignmentPage>();        // ← ADD THIS
            builder.Services.AddTransient<AssignmentDetailPage>();     // ← ADD THIS

            return builder.Build();
        }
    }
}