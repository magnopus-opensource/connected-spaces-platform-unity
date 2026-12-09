namespace InteropTestsXUnit;

using csp.common;
using csp.multiplayer;

public class RealtimeEngineTests
{
    [Fact]
    public void OfflineRealtimeEngineOwnsScriptSystem()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        // Each realtime engine creates and owns its own script system.
        ScriptSystem ScriptSystem = RealtimeEngine.GetScriptSystem();
        Assert.NotNull(ScriptSystem);
    }

    [Fact]
    public void SpaceEntityCanBeConstructedWithTheEngineScriptSystem()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);
        using SpaceEntity Entity = new SpaceEntity(RealtimeEngine, RealtimeEngine.GetScriptSystem(), LogSystem);

        Assert.NotNull(Entity.GetScript());
    }
}
