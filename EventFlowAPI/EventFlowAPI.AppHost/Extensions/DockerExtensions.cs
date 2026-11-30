using System.ComponentModel;
using System.Diagnostics;
using EventFlowAPI.AppHost.Configuration;
using Microsoft.Extensions.Hosting;

namespace EventFlowAPI.AppHost.Extensions
{
    internal static class DockerExtensions
    {
        private static readonly string[] InstallDirectories =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "DockerDesktop"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Docker", "Docker"),
        ];

        internal static IDistributedApplicationBuilder RunDockerDesktop(this IDistributedApplicationBuilder builder)
        {
            var options = builder.Configuration.GetConfiguration<DevEnvironmentOptions>(DevEnvironmentOptions.Section);

            if (options.AutoStartDocker && OperatingSystem.IsWindows() && !IsDockerRunning(options))
            {
                var exe = InstallDirectories.Select(directory => Path.Combine(directory, "Docker Desktop.exe")).FirstOrDefault(File.Exists);

                if (exe == null)
                {
                    Console.WriteLine("ERROR: Docker is not running and Docker Desktop was not found. Install it and start the AppHost again.");
                    Environment.Exit(1);
                }

                Console.WriteLine("Docker is not running - starting Docker Desktop...");
                Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });

                var startTimeout = TimeSpan.FromMinutes(options.StartTimeoutMinutes);
                var elapsed = Stopwatch.StartNew();

                while (!IsDockerRunning(options))
                {
                    if (elapsed.Elapsed > startTimeout)
                    {
                        Console.WriteLine($"ERROR: Docker did not become ready within {options.StartTimeoutMinutes} minutes. Check Docker Desktop and that 'docker' is on PATH.");
                        Environment.Exit(1);
                    }

                    Console.WriteLine("Waiting for Docker Desktop...");
                    Thread.Sleep(TimeSpan.FromSeconds(options.PollIntervalSeconds));
                }

                Console.WriteLine("Docker Desktop is ready. Starting the application...");
            }

            return builder;
        }

        private static bool IsDockerRunning(DevEnvironmentOptions options)
        {
            var docker = InstallDirectories.Select(directory => Path.Combine(directory, "resources", "bin", "docker.exe")).FirstOrDefault(File.Exists) ?? "docker";

            try
            {
                using var process = Process.Start(new ProcessStartInfo(docker, "info")
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                });

                if (process is null || !process.WaitForExit(TimeSpan.FromSeconds(options.InfoTimeoutSeconds)))
                {
                    process?.Kill(entireProcessTree: true);
                    return false;
                }

                return process.ExitCode == 0;
            }
            catch (Win32Exception)
            {
                return false;
            }
        }
    }
}
