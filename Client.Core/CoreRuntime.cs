// Client.Core/CoreRuntime.cs
// Minimal engine-agnostic runtime services for the shared core library.
// Both heads (MonoGame MuGame, Godot main) initialize this at boot.

using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Client.Main
{
    public static class CoreRuntime
    {
        /// <summary>Logger factory provided by the active engine head.</summary>
        public static ILoggerFactory? AppLoggerFactory { get; set; }

        /// <summary>
        /// Marshals an action onto the engine's main thread. The head assigns this
        /// at boot (MuGame: internal queue drained in Update; Godot: CallDeferred).
        /// </summary>
        public static Action<Action> ScheduleOnMainThread { get; set; } = action => action();
    }
}
