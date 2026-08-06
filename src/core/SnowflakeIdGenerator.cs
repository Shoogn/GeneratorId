using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace GeneratorId.Core;
public class SnowflakeIdGenerator : ISnowflakeIdGenerator
{
    private readonly long _epoch;
    private long _lastTimestamp = -1L;
    private long _sequence = 0L;

    private const int DataCenterIdBits = 10;
    private const int SequenceBits = 12;
    private const long MaxDataCenterId = -1L ^ (-1L << DataCenterIdBits);
    private const long MaxSequence = -1L ^ (-1L << SequenceBits);

    private const int DataCenterIdShift = SequenceBits;
    private const int TimestampShift = SequenceBits + DataCenterIdBits;

    private const long DataCenterIdMask = (1L << DataCenterIdBits) - 1;

    private bool _disposed;

    private readonly GeneratorIdOptions _options;
    private readonly ILogger<SnowflakeIdGenerator> _logger;
    public SnowflakeIdGenerator(IOptions<GeneratorIdOptions> options,
        ILogger<SnowflakeIdGenerator> logger)
    {
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? new NullLogger<SnowflakeIdGenerator>();

        if(_options.DataCenterId > MaxDataCenterId)
            throw new ArgumentException($"Datacenter ID can't be greater than {MaxDataCenterId}");

        _epoch = _options.EpochTimestamp.ToUnixTimeMilliseconds();
    }

    SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1, 1);
    public virtual async Task<long> GenerateIdAsync()
    {
        try
        {
            await semaphoreSlim.WaitAsync();
            long timestamp = GetCurrentTimestamp();

            if (timestamp < _lastTimestamp)
            {
                if (_options.UseConsolsLog)
                    _logger.LogCritical("Clock moved backwards! Current Timstamp is: {timestamp}, the last Timestamp is {_lastTimestamp}", timestamp, _lastTimestamp);
                throw new InvalidOperationException("Clock moved backwards!");
            }
               

            if (timestamp == _lastTimestamp)
            {
                _sequence = (_sequence + 1) & MaxSequence;
                if (_sequence == 0)
                    timestamp = WaitForNextMillis(timestamp);
            }
            else
            {
                _sequence = 0;
            }

            _lastTimestamp = timestamp;

            long result = ((timestamp - _epoch) << TimestampShift)
                 | (_options.DataCenterId << DataCenterIdShift)
                 | _sequence;

            if (_options.UseConsolsLog)
                _logger.LogInformation("the generated Id is: {result}", result);

            return result;
        }
        finally
        {
            semaphoreSlim.Release();
        }
    }


    public GeneratedIdResult DecodeGeneratedId(long id)
    {
        long timestampPart = id >> TimestampShift;
        DateTimeOffset timestampOffset = _options.EpochTimestamp.AddMilliseconds(timestampPart);

       
        long dataCenterId = (id >> DataCenterIdShift) & DataCenterIdMask;

        return new GeneratedIdResult
        {
            UtcDateTime = timestampOffset.UtcDateTime,
            UtcDateTimeOffset = timestampOffset,
            DataCenterId = dataCenterId,
            GeneratedId = id
        };
    }

    private long GetCurrentTimestamp() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    private long WaitForNextMillis(long currentTimestamp)
    {
        while (currentTimestamp <= _lastTimestamp)
            currentTimestamp = GetCurrentTimestamp();
        return currentTimestamp;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // no-op.
            }
            _disposed = true;
        }
    }
}
