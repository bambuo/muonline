using System.Collections.Concurrent;
using System.Text;
using Microsoft.Extensions.Logging;
using Client.Main.Core.Models; // For ScopeObject and derived types
using Client.Main.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq; // For ItemDatabase
using MUnique.OpenMU.Network.Packets;

namespace Client.Main.Core.Client
{
    /// <summary>
    /// 管理当前位于玩家视野或交互范围内的对象。
    /// 该类负责跟踪客户端可见的玩家、NPC、道具和金币。
    /// </summary>
    public class ScopeManager
    {
        private readonly ILogger<ScopeManager> _logger;
        private readonly CharacterState _characterState; // Needed for position-based calculations to determine proximity
        private readonly ConcurrentDictionary<ushort, ScopeObject> _objectsInScope = new(); // Thread-safe dictionary to store objects in scope, using masked IDs as keys
        private readonly Stack<PlayerScopeObject> _playerPool = new();
        private readonly Stack<NpcScopeObject> _npcPool = new();
        private readonly Stack<MoneyScopeObject> _moneyPool = new();
        private readonly object _poolLock = new();

        /// <summary>
        /// 初始化 <see cref="ScopeManager"/> 类的新实例。
        /// </summary>
        /// <param name="loggerFactory">用于为视野管理器创建日志记录器的日志记录器工厂。</param>
        /// <param name="characterState">提供玩家当前状态与位置信息的角色状态。</param>
        public ScopeManager(ILoggerFactory loggerFactory, CharacterState characterState)
        {
            _logger = loggerFactory.CreateLogger<ScopeManager>();
            _characterState = characterState;
        }

        /// <summary>
        /// 在视野中添加或更新玩家对象。
        /// 如果相同掩码 ID 的玩家已存在，则更新其信息；否则添加新玩家。
        /// </summary>
        /// <param name="maskedId">玩家的掩码 ID。</param>
        /// <param name="rawId">玩家的原始 ID。</param>
        /// <param name="x">玩家位置的 X 坐标。</param>
        /// <param name="y">玩家位置的 Y 坐标。</param>
        /// <param name="name">玩家名称。</param>
        public void AddOrUpdatePlayerInScope(ushort maskedId, ushort rawId, byte x, byte y, string name)
        {
            if (_objectsInScope.TryGetValue(maskedId, out var existing) && existing is PlayerScopeObject existingPlayer)
            {
                // 快速路径：直接修改现有对象，避免内存分配。
                existingPlayer.PositionX = x;
                existingPlayer.PositionY = y;
                existingPlayer.Name = name;
                existingPlayer.LastUpdate = DateTime.UtcNow;
            }
            else
            {
                // 替换类型不匹配的条目，或补入缺失条目。
                if (existing != null)
                {
                    ReturnScopeObject(existing);
                }
                var player = RentPlayer(maskedId, rawId, x, y, name);
                _objectsInScope[maskedId] = player;
            }
            _logger.LogTrace("Scope Add/Update: Player {Name} ({Id:X4}, Raw: {RawId:X4}) at [{X},{Y}]", name, maskedId, rawId, x, y);
        }

        /// <summary>
        /// 在视野中添加或更新 NPC 对象。
        /// 如果相同掩码 ID 的 NPC 已存在，则更新其信息；否则添加新 NPC。
        /// </summary>
        /// <param name="maskedId">NPC 的掩码 ID。</param>
        /// <param name="rawId">NPC 的原始 ID。</param>
        /// <param name="x">NPC 位置的 X 坐标。</param>
        /// <param name="y">NPC 位置的 Y 坐标。</param>
        /// <param name="typeNumber">NPC 的类型编号。</param>
        /// <param name="name">NPC 的可选名称。</param>
        public void AddOrUpdateNpcInScope(ushort maskedId, ushort rawId, byte x, byte y, ushort typeNumber, string name = null)
        {
            if (_objectsInScope.TryGetValue(maskedId, out var existing) && existing is NpcScopeObject existingNpc)
            {
                existingNpc.PositionX = x;
                existingNpc.PositionY = y;
                existingNpc.TypeNumber = typeNumber;
                existingNpc.Name = name;
                existingNpc.LastUpdate = DateTime.UtcNow;
            }
            else
            {
                if (existing != null)
                {
                    ReturnScopeObject(existing);
                }
                var npc = RentNpc(maskedId, rawId, x, y, typeNumber, name);
                _objectsInScope[maskedId] = npc;
            }
            _logger.LogTrace("Scope Add/Update: NPC Type {Type} ({Id:X4}, Raw: {RawId:X4}) at [{X},{Y}]", typeNumber, maskedId, rawId, x, y);
        }

        /// <summary>
        /// 在视野中添加或更新道具对象。
        /// 如果相同掩码 ID 的道具已存在，则更新其信息；否则添加新道具。
        /// </summary>
        /// <param name="maskedId">道具的掩码 ID。</param>
        /// <param name="rawId">道具的原始 ID。</param>
        /// <param name="x">道具位置的 X 坐标。</param>
        /// <param name="y">道具位置的 Y 坐标。</param>
        /// <param name="itemData">道具的原始数据。</param>
        public void AddOrUpdateItemInScope(ushort maskedId, ushort rawId, byte x, byte y, ReadOnlySpan<byte> itemData)
        {
            if (_objectsInScope.TryGetValue(maskedId, out var existing) && existing is ItemScopeObject existingItem)
            {
                existingItem.PositionX = x;
                existingItem.PositionY = y;
                // 道具在地面上时其数据通常不会变化，因此无需更新 ItemData 和 Description。
                existingItem.LastUpdate = DateTime.UtcNow;
            }
            else
            {
                var item = new ItemScopeObject(maskedId, rawId, x, y, itemData);
                _objectsInScope[maskedId] = item;
            }
            _logger.LogTrace("Scope Add/Update: Item ({Id:X4}, Raw: {RawId:X4}) at [{X},{Y}]", maskedId, rawId, x, y);
        }

        /// <summary>
        /// 在视野中添加或更新金币对象。
        /// 如果相同掩码 ID 的金币已存在，则更新其信息；否则添加新的金币对象。
        /// </summary>
        /// <param name="maskedId">金币对象的掩码 ID。</param>
        /// <param name="rawId">金币对象的原始 ID。</param>
        /// <param name="x">金币位置的 X 坐标。</param>
        /// <param name="y">金币位置的 Y 坐标。</param>
        /// <param name="amount">金币数量。</param>
        public void AddOrUpdateMoneyInScope(ushort maskedId, ushort rawId, byte x, byte y, uint amount)
        {
            if (_objectsInScope.TryGetValue(maskedId, out var existing) && existing is MoneyScopeObject existingMoney)
            {
                existingMoney.PositionX = x;
                existingMoney.PositionY = y;
                existingMoney.Amount = amount;
                existingMoney.LastUpdate = DateTime.UtcNow;
            }
            else
            {
                if (existing != null)
                {
                    ReturnScopeObject(existing);
                }
                var money = RentMoney(maskedId, rawId, x, y, amount);
                _objectsInScope[maskedId] = money;
            }
            _logger.LogTrace("Scope Add/Update: Money ({Id:X4}, Raw: {RawId:X4}) Amount {Amount} at [{X},{Y}]", maskedId, rawId, amount, x, y);
        }

        /// <summary>
        /// 根据掩码 ID 从视野中移除对象。
        /// </summary>
        /// <param name="maskedId">要移除对象的掩码 ID。</param>
        /// <returns>对象成功移除时返回 <c>true</c>，否则返回 <c>false</c>。</returns>
        public bool RemoveObjectFromScope(ushort maskedId)
        {
            if (_objectsInScope.TryRemove(maskedId, out var removedObject))
            {
                ReturnScopeObject(removedObject);
                _logger.LogTrace("🔭 Scope Remove: ID {Id:X4} ({Type}) - Success", maskedId, removedObject.ObjectType);
                return true;
            }
            else
            {
                // 仅在跟踪日志级别记录，以减少日志刷屏。
                if (_logger.IsEnabled(LogLevel.Trace))
                {
                    _logger.LogTrace("🔭 Scope Remove: ID {Id:X4} - Failed (Not Found)", maskedId);
                }
                return false;
            }
        }

        /// <summary>
        /// 尝试更新视野中对象的位置。
        /// </summary>
        /// <param name="maskedId">要更新对象的掩码 ID。</param>
        /// <param name="x">新的 X 坐标。</param>
        /// <param name="y">新的 Y 坐标。</param>
        /// <returns>对象位置更新成功时返回 <c>true</c>；视野中未找到对象时返回 <c>false</c>。</returns>
        public bool TryUpdateScopeObjectPosition(ushort maskedId, byte x, byte y)
        {
            if (_objectsInScope.TryGetValue(maskedId, out ScopeObject scopeObject))
            {
                scopeObject.PositionX = x;
                scopeObject.PositionY = y;
                scopeObject.LastUpdate = DateTime.UtcNow; // Update the last update timestamp
                return true;
            }
            return false;
        }

        // ---------- 对象池 ----------
        private PlayerScopeObject RentPlayer(ushort maskedId, ushort rawId, byte x, byte y, string name)
        {
            lock (_poolLock)
            {
                if (_playerPool.Count > 0)
                {
                    var obj = _playerPool.Pop();
                    obj.Reset(maskedId, rawId, x, y, name, CharacterClassNumber.DarkWizard, default);
                    return obj;
                }
            }
            return new PlayerScopeObject(maskedId, rawId, x, y, name);
        }

        private NpcScopeObject RentNpc(ushort maskedId, ushort rawId, byte x, byte y, ushort typeNumber, string name)
        {
            lock (_poolLock)
            {
                if (_npcPool.Count > 0)
                {
                    var obj = _npcPool.Pop();
                    obj.Reset(maskedId, rawId, x, y, typeNumber, name);
                    return obj;
                }
            }
            return new NpcScopeObject(maskedId, rawId, x, y, typeNumber, name);
        }

        private MoneyScopeObject RentMoney(ushort maskedId, ushort rawId, byte x, byte y, uint amount)
        {
            lock (_poolLock)
            {
                if (_moneyPool.Count > 0)
                {
                    var obj = _moneyPool.Pop();
                    obj.Reset(maskedId, rawId, x, y, amount);
                    return obj;
                }
            }
            return new MoneyScopeObject(maskedId, rawId, x, y, amount);
        }

        private void ReturnScopeObject(ScopeObject obj)
        {
            if (obj == null) return;

            lock (_poolLock)
            {
                switch (obj)
                {
                    case PlayerScopeObject player:
                        player.Name = string.Empty;
                        player.AppearanceData = default;
                        player.Class = CharacterClassNumber.DarkWizard;
                        _playerPool.Push(player);
                        break;
                    case NpcScopeObject npc:
                        npc.Name = null;
                        npc.TypeNumber = 0;
                        _npcPool.Push(npc);
                        break;
                    case MoneyScopeObject money:
                        money.Amount = 0;
                        _moneyPool.Push(money);
                        break;
                }
            }
        }

        /// <summary>
        /// 检查视野中是否存在指定掩码 ID 的对象。
        /// </summary>
        /// <param name="maskedId">要检查的掩码 ID。</param>
        /// <returns>视野中存在该 ID 的对象时返回 <c>true</c>，否则返回 <c>false</c>。</returns>
        public bool ScopeContains(ushort maskedId)
        {
            return _objectsInScope.ContainsKey(maskedId);
        }

        /// <summary>
        /// 获取视野中指定类型的所有对象。
        /// </summary>
        /// <param name="type">用于筛选的 <see cref="ScopeObjectType"/>。</param>
        /// <returns>指定类型的 <see cref="ScopeObject"/> 可枚举集合。</returns>
        public IEnumerable<ScopeObject> GetScopeItems(ScopeObjectType type)
        {
            // 返回快照，避免遍历期间修改集合导致问题。
            return _objectsInScope.Values.Where(obj => obj.ObjectType == type).ToList();
        }

        /// <summary>
        /// 按掩码 ID 获取视野对象。
        /// </summary>
        /// <param name="maskedId">要获取对象的掩码 ID。</param>
        /// <returns>找到时返回视野对象，否则返回 <c>null</c>。</returns>
        public ScopeObject GetScopeObjectByMaskedId(ushort maskedId)
        {
            _objectsInScope.TryGetValue(maskedId, out var scopeObject);
            return scopeObject;
        }

        /// <summary>
        /// 地图切换时仅清除视野中的地面掉落物和金币。
        /// 用于处理传送期间服务端未发送道具 OutOfScope 数据包的情况。
        /// </summary>
        public void ClearDroppedItemsFromScope()
        {
            var droppedItemsToRemove = new List<ushort>();

            foreach (var kvp in _objectsInScope)
            {
                if (kvp.Value.ObjectType == ScopeObjectType.Item || kvp.Value.ObjectType == ScopeObjectType.Money)
                {
                    droppedItemsToRemove.Add(kvp.Key);
                }
            }

            foreach (var maskedId in droppedItemsToRemove)
            {
                if (_objectsInScope.TryRemove(maskedId, out var removedItem))
                {
                    ReturnScopeObject(removedItem);
                    _logger.LogDebug("🗑️ Cleared dropped item from scope during map change: ID {Id:X4} ({Type})",
                        maskedId, removedItem.ObjectType);
                }
            }

            _logger.LogInformation("🗑️ Cleared {Count} dropped items from scope during map transition", droppedItemsToRemove.Count);
        }

        /// <summary>
        /// 清空视野并移除所有对象，可选择保留玩家自身角色。
        /// </summary>
        /// <param name="clearSelf">设为 <c>true</c> 时连玩家自身角色也一并清除，默认为 <c>false</c>。</param>
        public void ClearScope(bool clearSelf = false)
        {
            if (clearSelf || _characterState.Id == 0xFFFF)
            {
                _objectsInScope.Clear();
                _logger.LogInformation("🔭 Scope Cleared (All).");
            }
            else
            {
                // 保留自身，移除其他对象。
                if (_objectsInScope.TryGetValue(_characterState.Id, out var self))
                {
                    _objectsInScope.Clear();
                    _objectsInScope.TryAdd(_characterState.Id, self); // Re-add self to scope
                    _logger.LogInformation("🔭 Scope Cleared (Others). Kept Self ({Id:X4})", _characterState.Id);
                }
                else
                {
                    // 正常情况下设置 Id 后不应进入此分支，这里进行防御性处理。
                    _objectsInScope.Clear();
                    _logger.LogWarning("🔭 Scope Cleared (All - Self ID {Id:X4} not found in scope).", _characterState.Id);
                }
            }
        }

        /// <summary>
        /// 获取当前视野中所有对象的格式化字符串表示。
        /// </summary>
        /// <returns>列出视野中所有对象的字符串，各项使用 <see cref="ScopeObject.ToString()"/> 的结果。</returns>
        public string GetScopeListDisplay()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- Objects in Scope ---");
            if (_objectsInScope.IsEmpty)
            {
                sb.AppendLine(" (Scope is empty)");
            }
            else
            {
                foreach (var kvp in _objectsInScope.OrderBy(o => o.Key)) // Order by ID for consistent output
                {
                    sb.AppendLine($"  {kvp.Value}"); // Uses the ToString() override of ScopeObject for display
                }
            }
            sb.AppendLine($"--- Total: {_objectsInScope.Count} ---");
            return sb.ToString();
        }

        /// <summary>
        /// 尝试按原始 ID 获取视野对象的名称。
        /// </summary>
        /// <param name="rawId">对象的原始 ID。</param>
        /// <param name="name">方法返回时包含对象名称；对象不存在或没有名称时为 <c>null</c>。</param>
        /// <returns>成功获取对象名称时返回 <c>true</c>，否则返回 <c>false</c>。</returns>
        public bool TryGetScopeObjectName(ushort rawId, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string name)
        {
            ushort maskedId = (ushort)(rawId & 0x7FFF); // Always mask the raw ID before lookup

            if (_objectsInScope.TryGetValue(maskedId, out ScopeObject scopeObject))
            {
                switch (scopeObject.ObjectType)
                {
                    case ScopeObjectType.Player:
                        name = ((PlayerScopeObject)scopeObject).Name;
                        return true;
                    case ScopeObjectType.Npc:
                    case ScopeObjectType.Monster:
                        var npcObject = (NpcScopeObject)scopeObject;
                        // 优先使用 NpcDatabase。
                        name = NpcDatabase.GetNpcName(npcObject.TypeNumber);
                        // 数据库查询失败但 Name 存在时回退到 Name 属性；当前通常不需要此回退。
                        if (name.StartsWith("Unknown") && !string.IsNullOrWhiteSpace(npcObject.Name))
                        {
                            name = npcObject.Name;
                        }
                        return true;
                    case ScopeObjectType.Item:
                        name = ((ItemScopeObject)scopeObject).ItemDescription;
                        return true;
                    case ScopeObjectType.Money:
                        name = $"Zen ({((MoneyScopeObject)scopeObject).Amount})";
                        return true;
                    default:
                        name = $"Unknown Object Type ({scopeObject.ObjectType})";
                        _logger.LogWarning("Found object with ID {MaskedId:X4} but unknown type {Type}", maskedId, scopeObject.ObjectType);
                        return true; // Technically found, but type is unknown
                }
            }

            name = null;
            _logger.LogTrace("Object with masked ID {MaskedId:X4} (from RawID {RawId:X4}) not found in scope.", maskedId, rawId);
            return false;
        }

        /// <summary>
        /// 在视野中查找最近可拾取对象（道具或金币）的原始 ID。
        /// </summary>
        /// <param name="outOfRange">找到对象但超出拾取范围时设为 <c>true</c>。</param>
        /// <returns>最近可拾取对象的原始 ID；拾取范围内没有道具或金币时返回 <c>null</c>。</returns>
        public ushort? FindNearestPickupItemRawId(out bool outOfRange)
        {
            outOfRange = false;
            double minDistanceSq = double.MaxValue;
            ScopeObject nearestObject = null;

            // 将 ItemScopeObject 和 MoneyScopeObject 都视为可拾取对象。
            var groundItems = GetScopeItems(ScopeObjectType.Item).Concat(GetScopeItems(ScopeObjectType.Money));

            foreach (var obj in groundItems)
            {
                if (obj.PositionX == 0 && obj.PositionY == 0)
                {
                    continue; // Ignore items with invalid (0,0) position
                }

                double distSq = DistanceSquared(_characterState.PositionX, _characterState.PositionY, obj.PositionX, obj.PositionY);
                if (distSq < minDistanceSq)
                {
                    minDistanceSq = distSq;
                    nearestObject = obj;
                }
            }

            const double maxPickupDistanceSq = 5 * 5; // Example: Maximum pickup distance squared (5 units)
            if (nearestObject != null && minDistanceSq <= maxPickupDistanceSq)
            {
                _logger.LogInformation("Nearest object found: {Object} at distance squared {DistanceSq}", nearestObject, minDistanceSq);
                return nearestObject.RawId;
            }
            else if (nearestObject != null)
            {
                _logger.LogInformation("Nearest object {Object} is too far away (Distance Squared: {DistanceSq})", nearestObject, minDistanceSq);
                outOfRange = true;
                return null;
            }
            else
            {
                _logger.LogInformation("No items or money found nearby.");
                return null;
            }
        }

        /// <summary>
        /// 在视野中查找最近可拾取对象（道具或金币）的原始 ID。
        /// </summary>
        /// <returns>最近可拾取对象的原始 ID；拾取范围内没有道具或金币时返回 <c>null</c>。</returns>
        public ushort? FindNearestPickupItemRawId()
        {
            return FindNearestPickupItemRawId(out _);
        }

        /// <summary>
        /// 计算两点之间的距离平方。
        /// </summary>
        /// <param name="x1">第一个点的 X 坐标。</param>
        /// <param name="y1">第一个点的 Y 坐标。</param>
        /// <param name="x2">第二个点的 X 坐标。</param>
        /// <param name="y2">第二个点的 Y 坐标。</param>
        /// <returns>两点之间距离的平方。</returns>
        private static double DistanceSquared(double x1, double y1, double x2, double y2)
        {
            double dx = x1 - x2;
            double dy = y1 - y2;
            return (dx * dx) + (dy * dy);
        }
    }
}
