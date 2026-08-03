namespace VisionTech.UnitTests;

/// <summary>
/// Base class for unit tests providing common setup
/// </summary>
public abstract class UnitTestBase
{
    protected readonly MockRepository MockRepository = new(MockBehavior.Strict);
    protected TestMetadata Metadata { get; } = new();

    public virtual void Dispose()
    {
        MockRepository.VerifyAll();
    }
}

public class TestMetadata
{
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public string TestName { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
}
