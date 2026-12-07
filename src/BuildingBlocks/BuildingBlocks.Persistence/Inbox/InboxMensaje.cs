namespace BuildingBlocks.Persistence.Inbox;

public sealed class InboxMensaje
{
    public InboxMensaje(Guid messageId, DateTimeOffset procesadoEn)
    {
        MessageId = messageId;
        ProcesadoEn = procesadoEn;
    }

    public Guid MessageId { get; private set; }

    public DateTimeOffset ProcesadoEn { get; private set; }
}
