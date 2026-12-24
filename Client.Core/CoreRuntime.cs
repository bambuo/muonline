// Client.Core/CoreRuntime.cs
// 共享核心库所需的最小引擎无关运行时服务。
// MonoGame 的 MuGame 和 Godot 的 main 入口在启动时都会初始化此类。

using System;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Client.Main
{
    public static class CoreRuntime
    {
        /// <summary>由当前活动的引擎入口项目提供的日志记录器工厂。</summary>
        public static ILoggerFactory? AppLoggerFactory { get; set; }

        /// <summary>
        /// 将操作调度到引擎主线程。平台入口项目在启动时赋值：
        /// MuGame 使用在 Update 中处理的内部队列，Godot 使用 CallDeferred。
        /// </summary>
        public static Action<Action> ScheduleOnMainThread { get; set; } = action => action();
    }
}
