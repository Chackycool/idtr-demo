namespace IDTR.Demo.Services;

public sealed class UserSession
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = "#6750A4";
    public bool IsJoined { get; private set; }

    public void Join(string name, string color)
    {
        Name = name;
        Color = color;
        IsJoined = true;
    }

    public void Leave()
    {
        Name = string.Empty;
        Color = "#6750A4";
        IsJoined = false;
    }
}
