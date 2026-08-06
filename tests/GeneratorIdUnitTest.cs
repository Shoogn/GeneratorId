using GeneratorId.Core;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection.Emit;

namespace GeneratorId.Tests;

[TestFixture]
public class GeneratorIdUnitTest
{
    private ISnowflakeIdGenerator _generatorIdGenerator;
    [SetUp]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSnowflakeIdGeneratorId(o =>
        {
            o.DataCenterId = 1;
            o.EpochTimestamp = new DateTimeOffset(2025, 7, 9, 0, 0, 0, TimeSpan.Zero);
            o.UseConsolsLog = false;

        });
        var serviceProvider = services.BuildServiceProvider();
        _generatorIdGenerator = serviceProvider.GetService<ISnowflakeIdGenerator>() ??
            throw new ArgumentNullException(nameof(_generatorIdGenerator));
    }

    [Test]
    public async Task Should_Generate_Id_Return_A_Type_Of_Long()
    {
        var Id = await _generatorIdGenerator.GenerateIdAsync();
        Assert.That(Id, Is.TypeOf<long>());
    }

    [Test]
    public async Task Should_Generate_Unique_Ids()
    {
        var ids = new HashSet<long>();
        for (int i = 0; i < 10000; i++)
        {
            var id = await _generatorIdGenerator.GenerateIdAsync();
            Assert.That(ids.Contains(id), Is.False, $"Duplicate ID found at iteration {i}: {id}");
            ids.Add(id);
        }
    }

    [Test]
    public async Task Should_Generate_Unique_Ids_V2()
    {
        List<long> ids = new List<long>();
        for (int i = 0; i < 100000; i++)
        {
            var id = await _generatorIdGenerator.GenerateIdAsync();
            ids.Add(id);

            // The magic is here
            var listUniquness = ids.Count != ids.Distinct().Count();

            Assert.That(listUniquness, Is.False, $"Duplicate ID found at iteration {i}: {id}");

        }
    }

    [Test]
    public async Task Should_Extract_Correct_DataCenterId_And_Timestamp()
    {
        var id = await _generatorIdGenerator.GenerateIdAsync();
        var idGeneratedResult = _generatorIdGenerator.DecodeGeneratedId(id);

        var dateTime = DateTimeOffset.UtcNow;
        var diff = Math.Abs((dateTime - idGeneratedResult.UtcDateTimeOffset).TotalMicroseconds);

        Assert.That(idGeneratedResult.DataCenterId, Is.EqualTo(1));
        Assert.That(diff, Is.LessThanOrEqualTo(1000));
    }

    [Test]
    public async Task Should_Produce_Generating_Ids_In_Increasing_Order()
    {
        var ids = new List<long>();
        for (int i = 0; i < 1000; i++)
        {
            ids.Add(await _generatorIdGenerator.GenerateIdAsync());
        }

        for (int i = 1; i < ids.Count; i++)
        {
            Assert.That(ids[i], Is.GreaterThan(ids[i - 1]));
        }
    }

    [Test]
    public async Task Should_Be_ThreadSafe()
    {
        var tasks = new List<Task<long>>();
        for (int i = 0; i < 1000; i++)
        {
            tasks.Add(Task.Run(() => _generatorIdGenerator.GenerateIdAsync()));
        }

        var results = await Task.WhenAll(tasks);
        Console.WriteLine($"Generated {results.Length} IDs.");


        var uniqueIds = results.Distinct().Count();
        Console.WriteLine($"Unique IDs: {uniqueIds}");

        Assert.That(results.Length, Is.EqualTo(uniqueIds));
    }
}
