namespace BuildingBlocks.Persistence.Inbox;

/// <summary>Mensaje ya procesado. Si llega otra vez el mismo MessageId, se descarta sin repetir el trabajo.</summary>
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
