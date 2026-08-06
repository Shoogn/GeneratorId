using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GeneratorId.Core;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((_, services) =>
    {
        services.AddSnowflakeIdGeneratorId(options =>
        {
            options.DataCenterId = 7;
            options.EpochTimestamp = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
            options.UseConsolsLog = false;
        });
    }).Build();

var idServive = host.Services.GetRequiredService<ISnowflakeIdGenerator>();

var uniqueId = await idServive.GenerateIdAsync();
Console.WriteLine("The unique Id is: {0}", uniqueId);
Console.WriteLine("*******************************");
Console.ReadLine();