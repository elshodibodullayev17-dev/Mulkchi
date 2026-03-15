#nullable disable

using Mulkchi.Api.Models.Foundations.Users;

namespace Mulkchi.Api.Models.Foundations.Messages;

public class Message
{
    public Guid Id { get; set; }
    public string Content { get; set; }
    public MessageType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTimeOffset? ReadAt { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public Guid? PropertyId { get; set; }
    public Guid? HomeRequestId { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
    public DateTimeOffset UpdatedDate { get; set; }
    public DateTimeOffset? DeletedDate { get; set; }
    
    public virtual User Sender { get; set; }
    public virtual User Receiver { get; set; }
}
