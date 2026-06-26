using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PhotoAnalyzer.Services;

namespace PhotoAnalyzer
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            ConfigureServices(services);

            using (var serviceProvider = services.BuildServiceProvider())
            {
                var mainForm = serviceProvider.GetRequiredService<PhotoAnalyzer>();
                Application.Run(mainForm);
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging(configure => configure.AddDebug());
            services.AddSingleton<IProcessService, ProcessService>();
            services.AddSingleton<PhotoAnalyzer>();
        }
    }
}