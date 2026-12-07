namespace InteropTestsXUnit;

using csp.common;
using csp.multiplayer;
using System;
using System.Diagnostics;

public class PointerEquatableTests
{
    /*
     * Test that Equals, ==, and Hash works as expected for types declared as pointer equatable types
     */
    [Fact]
    public async Task IsEquatableType()
    {
        /* Check that types marked as equatable inherit the interface
           Don't need to do every type, just check the typemapping is working */

        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        using SpaceEntity SpaceEntity = await RealtimeEngine.CreateEntityAsync("SpaceEntity", new SpaceTransform(), null);
        Assert.IsAssignableFrom<IEquatable<SpaceEntity>>(SpaceEntity);
    }

    [Fact]
    public async Task EqualsReflexiveSameInstance()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        using SpaceEntity SpaceEntity = await RealtimeEngine.CreateEntityAsync("SpaceEntity", new SpaceTransform(), null);

        Assert.True(SpaceEntity.Equals(SpaceEntity));
        Assert.True(SpaceEntity == SpaceEntity);
    }

    [Fact]
    public async Task EqualsWithNull()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        using SpaceEntity SpaceEntity = await RealtimeEngine.CreateEntityAsync("SpaceEntity", new SpaceTransform(), null);

        Assert.False(SpaceEntity.Equals(null));
    }

    [Fact]
    public async Task DifferentProxyObjectsSameUnderlyingEqual()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        // The proxy objects we have will be different, but they will still compare equal
        // due to holding pointers to the same C++ memory.
        using SpaceEntity SpaceEntity1 = await RealtimeEngine.CreateEntityAsync("Name", new SpaceTransform(), null);
        using SpaceEntity SpaceEntity2 = RealtimeEngine.GetEntityByIndex(0);

        Assert.True(SpaceEntity1.Equals(SpaceEntity2));
        Assert.True(SpaceEntity1 == SpaceEntity2);
        Assert.False(SpaceEntity1 != SpaceEntity2);
    }

    [Fact]
    public async Task NotEqual()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        // Any two pointer unique equatable types are not equal, even if they have the same values
        using SpaceEntity SpaceEntity1 = await RealtimeEngine.CreateEntityAsync("SpaceEntity1", new SpaceTransform(), null);
        using SpaceEntity SpaceEntity2 = await RealtimeEngine.CreateEntityAsync("SpaceEntity2", new SpaceTransform(), null);

        Assert.False(SpaceEntity1.Equals(SpaceEntity2));
        Assert.False(SpaceEntity1 == SpaceEntity2);
        Assert.True(SpaceEntity1 != SpaceEntity2);
    }

    [Fact]
    public async Task EqualHashCodes()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        // Hash codes for pointer equality is just the pointer value itself. So the same underlying
        // C++ memory should have the same hash
        using SpaceEntity SpaceEntity1 = await RealtimeEngine.CreateEntityAsync("Name", new SpaceTransform(), null);
        using SpaceEntity SpaceEntity2 = RealtimeEngine.GetEntityByIndex(0);

        Assert.Equal(SpaceEntity1, SpaceEntity2);
        Assert.Equal(SpaceEntity1.GetHashCode(), SpaceEntity2.GetHashCode());
    }

    [Fact]
    public async Task NotEqualHashCodes()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        //Different pointers, different hashes
        using SpaceEntity SpaceEntity1 = await RealtimeEngine.CreateEntityAsync("SpaceEntity1", new SpaceTransform(), null);
        using SpaceEntity SpaceEntity2 = await RealtimeEngine.CreateEntityAsync("SpaceEntity2", new SpaceTransform(), null);

        Assert.NotEqual(SpaceEntity1, SpaceEntity2);
        Assert.NotEqual(SpaceEntity1.GetHashCode(), SpaceEntity2.GetHashCode());
    }

    [Fact]
    public async Task DeferToTypedEquals()
    {
        using LogSystem LogSystem = new LogSystem();
        using OfflineRealtimeEngine RealtimeEngine = new OfflineRealtimeEngine(LogSystem);

        //Boxed comparison should defer to the typed one
        using SpaceEntity SpaceEntity1 = await RealtimeEngine.CreateEntityAsync("Name", new SpaceTransform(), null);
        using SpaceEntity SpaceEntity2 = RealtimeEngine.GetEntityByIndex(0);

        Assert.True(SpaceEntity1.Equals((object)SpaceEntity2));
    }
}
