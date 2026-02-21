namespace RabbitMQ.Shared.Models;

/// <summary>
/// ?? Log mesaj? modeli. Direct Exchange örne?inde kullan?l?r.
/// Farkl? seviyelerdeki loglar farkl? kuyruklara yönlendirilir.
/// </summary>
public class LogMessage
{
    public string Level { get; set; } = string.Empty;   // "info" veya "error"
    public string Message { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public override string ToString()
        => $"[{Level.ToUpper()}] {Timestamp:HH:mm:ss} - {Source}: {Message}";
}
