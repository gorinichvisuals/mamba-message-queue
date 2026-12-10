using MambaMQ.Client.NET;
using MambaMQ.Client.NET.Configure;
using MambaMQ.Protocol.Messages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMamba(options =>
{
    options.Host = "localhost";
    options.Port = 8024;
    options.ServiceName = "Subscriber.Example";
    options.Credentials.Password = "admin";
    options.Credentials.Username = "admin";
});

using IHost app = builder.Build();
await app.StartAsync();

IMamba mamba = app.Services.GetRequiredService<IMamba>();

int totalMessages = 0;

await foreach (MambaMessage message in mamba.SubscribeQueueAsync("queue.fifo", true))
{
    totalMessages += 1;
    
    if (totalMessages % 5_000 == 0)
        Console.WriteLine($"Messages received: {totalMessages}");
}