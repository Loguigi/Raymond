using Aspire.Hosting.Docker;
using Aspire.Hosting.Docker.Resources.ComposeNodes;
using Aspire.Hosting.Docker.Resources.ServiceNodes;
using Aspire.Hosting.Dotnet;

namespace Raymond.AppHost;

public static class Extensions
{
    private static Action<DockerComposeServiceResource, Service> ConfigureDockerService(string dockerSocketSource)
    {
        return (_, service) =>
        {
            service.Restart = "unless-stopped";

            service.Volumes.Add(new Volume
            {
                Name = "docker-socket",
                Type = "bind",
                Source = dockerSocketSource,
                Target = "/var/run/docker.sock",
                ReadOnly = false
            });
        };
    }

    public static IResourceBuilder<DotnetProjectResource> AddRaymondDiscordBot(
        this IDistributedApplicationBuilder builder,
        IResourceBuilder<IResourceWithConnectionString> sql)
    {
        var bot = builder.AddDotnetProject("raymond-bot", "../Raymond.Bot/Raymond.Bot.csproj");

        var token = builder.AddParameter("RaymondToken", true);
        var adminId = builder.AddParameter("DiscordAdminId", true);

        var timezone = builder.AddParameter("SchedulingTimezone");
        var discordSyncCron = builder.AddParameter("SchedulingDiscordSync");
        var birthdaysCron = builder.AddParameter("SchedulingBirthdays");
        var guildEventsCron = builder.AddParameter("SchedulingGuildEvents");

        builder.AddParameter("DockerSocketSource");
        var dockerSocketSource = builder.Configuration["Parameters:DockerSocketSource"] ?? string.Empty;

        return bot
            .WithReference(sql)
            .WithEnvironment("RaymondToken", token)
            .WithEnvironment("AdminId", adminId)
            .WithEnvironment("Scheduling__Timezone", timezone)
            .WithEnvironment("Scheduling__DiscordSync", discordSyncCron)
            .WithEnvironment("Scheduling__Birthdays", birthdaysCron)
            .WithEnvironment("Scheduling__GuildEvents", guildEventsCron)
            .WithEnvironment("DOCKER_HOST", "unix:///var/run/docker.sock")
            .PublishAsDockerComposeService(ConfigureDockerService(dockerSocketSource));
    }
}