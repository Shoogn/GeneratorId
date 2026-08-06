using GeneratorId.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSnowflakeIdGeneratorId(options =>
{
    options.DataCenterId = 1;
    options.EpochTimestamp = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
    options.UseConsolsLog = false;
});

var app = builder.Build();

app.MapGet("/", async (ISnowflakeIdGenerator generatorId) =>
{
    var uniqueId = await generatorId.GenerateIdAsync();
    var decodeId = generatorId.DecodeGeneratedId(uniqueId);
    Console.WriteLine("The unique Id is: {0}", uniqueId);
    Console.WriteLine("The DataCenterId Id is: {0}", decodeId.DataCenterId);
    Console.WriteLine("The UtcDateTime Id is: {0}", decodeId.UtcDateTime);
    Console.WriteLine("The UtcDateTimeOffset Id is: {0}", decodeId.UtcDateTimeOffset);
    return uniqueId;
});

app.Run();
