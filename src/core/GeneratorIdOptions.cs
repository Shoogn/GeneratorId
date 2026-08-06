namespace GeneratorId.Core;

public  class GeneratorIdOptions
{
    /// <summary>
    /// Get or set epoch timestamp.
    /// </summary>
    public DateTimeOffset EpochTimestamp { get; set; }

    /// <summary>
    /// Get or set data center id.
    /// </summary>
    public long DataCenterId { get; set; }

    /// <summary>
    /// Get or set use console log, to send data and show it in the console.
    /// </summary>
    public bool UseConsolsLog { get; set; }
}
