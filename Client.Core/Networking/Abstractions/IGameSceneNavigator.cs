// Client.Core/Networking/Abstractions/IGameSceneNavigator.cs
// Scene navigation abstraction used by NetworkManager when respawn/map-change
// packets arrive. The MonoGame head implements it against MuGame.ActiveScene
// (GameScene/SelectCharacterScene), keeping the shared library engine-free.

using System.Threading.Tasks;

namespace Client.Main.Networking
{
    /// <summary>
    /// Engine-side scene queries and mutations needed when the server moves the
    /// local character (respawn, teleport, map change).
    /// </summary>
    public interface IGameSceneNavigator
    {
        /// <summary>True while the character-selection scene is active (respawn defers to it).</summary>
        bool IsSelectingCharacter { get; }

        /// <summary>True while the in-game scene is active.</summary>
        bool IsInGameScene { get; }

        /// <summary>True when the current world already shows the given map.</summary>
        bool IsCurrentWorldMap(ushort mapId);

        /// <summary>Switches to a freshly created in-game scene.</summary>
        void ChangeToNewGameScene();

        /// <summary>
        /// Resets the local hero to the given tile/heading after a respawn or
        /// teleport, synchronizing movement targets to avoid spurious walks.
        /// </summary>
        void ResetHero(byte x, byte y, byte direction);

        /// <summary>
        /// Attempts to switch the current world to the given map.
        /// Returns false when the map id has no registered world (caller then
        /// recreates the game scene).
        /// </summary>
        Task<bool> TryChangeMapAsync(ushort mapId);
    }
}