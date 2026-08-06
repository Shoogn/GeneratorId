namespace GeneratorId.Core;
public struct GeneratedIdResult
{
    public long GeneratedId { get; set; }
    public DateTime UtcDateTime { get; set; }
    public DateTimeOffset UtcDateTimeOffset { get; set; }
    public long DataCenterId { get; set; }
}
