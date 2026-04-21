using Foster.Framework.Diagnostics;


namespace Foster.Framework;

/// <summary>
/// Keys used for profiling the game class.
/// </summary>
public static class GameProfilingKeys
{
    public static readonly ProfilingKey Game = new ("Game");

    /// <summary>
    /// Profiling initialization of a Game instance.
    /// </summary>
    public static readonly ProfilingKey GameInitialize = new (Game, "Initialize");

    /// <summary>
    /// Profiling load content of a Game instance.
    /// </summary>
    public static readonly ProfilingKey GameLoadContent = new (Game, "LoadContent");

    /// <summary>
    /// Profiling initialization of a <see cref="IGameSystemBase"/>.
    /// </summary>
    public static readonly ProfilingKey GameSystemInitialize = new (Game, "GameSystem.Initialize");

    /// <summary>
    /// Profiling LoadContent of a <see cref="IGameSystemBase"/>.
    /// </summary>
    public static readonly ProfilingKey GameSystemLoadContent = new (Game, "GameSystem.LoadContent");

    /// <summary>
    /// Profiling Draw() method of a <see cref="GameBase"/>. This profiling is only used through markers published every seconds.
    /// </summary>
    public static readonly ProfilingKey GameDraw = new (Game, "Draw");

    /// <summary>
    /// Profiling EndDraw() method of a <see cref="GameBase"/>. This profiling is only used through markers published every seconds.
    /// </summary>
    public static readonly ProfilingKey GameEndDraw = new (Game, "EndDraw");

    /// <summary>
    /// Profiling Update() method of a <see cref="GameBase"/>. This profiling is only used through markers published every seconds.
    /// </summary>
    public static readonly ProfilingKey GameUpdate = new (Game, "Update");

    /// <summary>
    /// Profiling Draw() method of a <see cref="GameBase"/>. This profiling is only used through markers published every seconds.
    /// </summary>
    public static readonly ProfilingKey GameDrawFPS = new (Game, "DrawFPS");

    /// <summary>
    /// Profiling Object Database initialization.
    /// </summary>
    public static readonly ProfilingKey ObjectDatabaseInitialize = new (Game, "ObjectDatabase.Initialize");

    /// <summary>
    /// Profiling Entity processors initialization.
    /// </summary>
    public static readonly ProfilingKey EntityProcessorInitialize = new (Game, "EntityProcessor.Initialize");
}
