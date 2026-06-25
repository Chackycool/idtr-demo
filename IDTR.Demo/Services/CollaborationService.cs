namespace IDTR.Demo.Services;

public sealed class CollaborationService
{
    private static readonly string[] Colors =
    [
        "#D32F2F", "#1976D2", "#388E3C", "#7B1FA2", "#F57C00", "#00796B"
    ];

    private readonly Lock _gate = new();
    private readonly Dictionary<Guid, ParticipantSnapshot> _participants = [];

    public event Action<CollaborationEvent>? Changed;

    public JoinResult TryJoin(Guid sessionId, string name, bool cameraEnabled = false)
    {
        ParticipantSnapshot participant;
        lock (_gate)
        {
            if (_participants.Values.Any(item =>
                    item.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                return new JoinResult(false, string.Empty, "Це ім'я вже використовується.");
            }

            var color = Colors[_participants.Count % Colors.Length];
            participant = new ParticipantSnapshot(
                sessionId,
                name,
                color,
                DateTime.UtcNow,
                null,
                DraftSnapshot.Empty,
                cameraEnabled);
            _participants[sessionId] = participant;
        }

        Notify(new CollaborationEvent(CollaborationEventKind.Presence, sessionId));
        return new JoinResult(true, participant.Color, null);
    }

    public void Leave(Guid sessionId)
    {
        var removed = false;
        lock (_gate)
            removed = _participants.Remove(sessionId);

        if (removed)
            Notify(new CollaborationEvent(CollaborationEventKind.Presence, sessionId));
    }

    public void UpdateCursor(Guid sessionId, CursorSnapshot cursor)
    {
        lock (_gate)
        {
            if (!_participants.TryGetValue(sessionId, out var participant))
                return;

            _participants[sessionId] = participant with { Cursor = cursor, LastSeenUtc = DateTime.UtcNow };
        }

        Notify(new CollaborationEvent(CollaborationEventKind.Cursor, sessionId));
    }

    public void UpdateDraft(Guid sessionId, DraftSnapshot draft)
    {
        lock (_gate)
        {
            if (!_participants.TryGetValue(sessionId, out var participant))
                return;

            _participants[sessionId] = participant with { Draft = draft, LastSeenUtc = DateTime.UtcNow };
        }

        Notify(new CollaborationEvent(CollaborationEventKind.Draft, sessionId));
    }

    public void UpdateCamera(Guid sessionId, bool cameraEnabled)
    {
        lock (_gate)
        {
            if (!_participants.TryGetValue(sessionId, out var participant))
                return;

            _participants[sessionId] = participant with
            {
                CameraEnabled = cameraEnabled,
                LastSeenUtc = DateTime.UtcNow
            };
        }

        Notify(new CollaborationEvent(CollaborationEventKind.Camera, sessionId));
    }

    public void NotifyMaterialsChanged(Guid sessionId) =>
        Notify(new CollaborationEvent(CollaborationEventKind.Materials, sessionId));

    public IReadOnlyList<ParticipantSnapshot> GetParticipants()
    {
        lock (_gate)
            return _participants.Values.OrderBy(item => item.Name).ToArray();
    }

    private void Notify(CollaborationEvent collaborationEvent) => Changed?.Invoke(collaborationEvent);
}

public sealed record JoinResult(bool Success, string Color, string? Error);

public sealed record CollaborationEvent(CollaborationEventKind Kind, Guid SourceSessionId);

public enum CollaborationEventKind
{
    Presence,
    Cursor,
    Draft,
    Camera,
    Materials
}

public sealed record ParticipantSnapshot(
    Guid SessionId,
    string Name,
    string Color,
    DateTime LastSeenUtc,
    CursorSnapshot? Cursor,
    DraftSnapshot Draft,
    bool CameraEnabled);

public sealed record CursorSnapshot(double X, double Y, string Location);

public sealed record DraftSnapshot(
    string Code,
    string Name,
    string Group,
    string Unit,
    decimal Stock,
    string Supplier,
    bool IsEditing)
{
    public static DraftSnapshot Empty { get; } = new("", "", "", "", 0, "", false);
    public bool HasContent => IsEditing ||
                              !string.IsNullOrWhiteSpace(Code) ||
                              !string.IsNullOrWhiteSpace(Name) ||
                              !string.IsNullOrWhiteSpace(Supplier) ||
                              Stock != 0;
}
