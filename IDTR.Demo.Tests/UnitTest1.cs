namespace IDTR.Demo.Tests;

public sealed class CollaborationServiceTests
{
    [Fact]
    public void ThreeParticipantsReceiveRealtimeEvents()
    {
        var service = new IDTR.Demo.Services.CollaborationService();
        var events = new List<IDTR.Demo.Services.CollaborationEvent>();
        service.Changed += events.Add;

        var pc = Guid.NewGuid();
        var phone = Guid.NewGuid();
        var tablet = Guid.NewGuid();

        Assert.True(service.TryJoin(pc, "Олег-PC").Success);
        Assert.True(service.TryJoin(phone, "Анна-Phone", cameraEnabled: true).Success);
        Assert.True(service.TryJoin(tablet, "Ігор-Tablet").Success);
        Assert.Equal(3, service.GetParticipants().Count);

        service.UpdateCursor(phone, new(0.25, 0.75, "Назва"));
        service.UpdateDraft(phone, new("LIVE-01", "Вводиться наживо", "Метал", "кг", 12, "Phone supplier", false));
        service.NotifyMaterialsChanged(tablet);

        var phoneState = Assert.Single(service.GetParticipants(), item => item.SessionId == phone);
        Assert.Equal("Назва", phoneState.Cursor!.Location);
        Assert.Equal("LIVE-01", phoneState.Draft.Code);
        Assert.True(phoneState.CameraEnabled);
        Assert.Contains(events, item => item.Kind == IDTR.Demo.Services.CollaborationEventKind.Cursor);
        Assert.Contains(events, item => item.Kind == IDTR.Demo.Services.CollaborationEventKind.Draft);
        Assert.Contains(events, item => item.Kind == IDTR.Demo.Services.CollaborationEventKind.Materials);

        service.UpdateCamera(phone, false);
        Assert.False(Assert.Single(service.GetParticipants(), item => item.SessionId == phone).CameraEnabled);
        Assert.Contains(events, item => item.Kind == IDTR.Demo.Services.CollaborationEventKind.Camera);

        service.Leave(phone);
        Assert.Equal(2, service.GetParticipants().Count);
    }

    [Fact]
    public void DuplicateDisplayNameIsRejected()
    {
        var service = new IDTR.Demo.Services.CollaborationService();

        Assert.True(service.TryJoin(Guid.NewGuid(), "Олег").Success);
        Assert.False(service.TryJoin(Guid.NewGuid(), "олег").Success);
    }
}
