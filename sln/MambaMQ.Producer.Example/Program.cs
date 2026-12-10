using MambaMQ.Client.NET;
using MambaMQ.Client.NET.Configure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMamba(options =>
{
    options.Host = "localhost";
    options.Port = 8024;
    options.ServiceName = "Producer.Example";
    options.Credentials.Password = "admin";
    options.Credentials.Username = "admin";
});

using IHost app = builder.Build();
await app.StartAsync();

IMamba mamba = app.Services.GetRequiredService<IMamba>();

for (int i = 1; i <= 50000; i++)
{
    await mamba.PublishToQueueAsync(
        "queue.fifo",
        new TestMessage
        {
            Message = $"Hello World Producer Message: #{i}"
        });
}

internal class TestMessage
{
    public required string Message { get; set; }
}