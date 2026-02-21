namespace RabbitMQ.Shared.Models;

/// <summary>
/// ?? Sipari? olu?turuldu?unda kuyru?a gönderilecek mesaj modeli.
/// Gerçek projelerde bu tür event/message modelleri Shared projede tutulur,
/// böylece Publisher ve Consumer ayn? modeli kullan?r.
/// </summary>
public class OrderCreatedEvent
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public override string ToString()
        => $"[Sipari? #{OrderId}] {CustomerName} - {TotalAmount:C} ({CreatedAt:HH:mm:ss})";
}
