namespace GeneratorId.Core;
public interface ISnowflakeIdGenerator : IDisposable
{
    Task<long> GenerateIdAsync();
    GeneratedIdResult DecodeGeneratedId(long id);
}
