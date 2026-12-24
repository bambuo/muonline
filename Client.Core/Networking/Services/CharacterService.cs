using Microsoft.Extensions.Logging;
using MUnique.OpenMU.Network;
using Client.Main.Networking.PacketHandling;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MUnique.OpenMU.Network.Packets.ClientToServer;
using MUnique.OpenMU.Network.Packets;
using Client.Main.Core.Client;

namespace Client.Main.Networking.Services
{
    /// <summary>
    /// 管理向游戏服务端发送角色相关数据包，
    /// 包括角色列表请求、角色选择、移动和动画。
    /// </summary>
    public class CharacterService
    {
        private readonly ConnectionManager _connectionManager;
        private readonly ILogger<CharacterService> _logger;

        /// <summary>
        /// 记录最近一次请求删除的角色名称。
        /// 用于在删除成功后更新缓存的角色列表。
        /// </summary>
        public string LastDeletedCharacterName { get; set; }

        public CharacterService(
            ConnectionManager connectionManager,
            ILogger<CharacterService> logger)
        {
            _connectionManager = connectionManager;
            _logger = logger;
        }

        /// <summary>
        /// 请求将背包中的道具丢到指定地块。
        /// </summary>
        /// <param name="tileX">目标地块的 X 坐标。</param>
        /// <param name="tileY">目标地块的 Y 坐标。</param>
        /// <param name="inventorySlot">背包槽位索引，包含服务端偏移，例如 12 + y*8 + x。</param>
        public async Task SendDropItemRequestAsync(byte tileX, byte tileY, byte inventorySlot)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send drop item request.");
                return;
            }

            _logger.LogInformation("Sending drop item request: Slot={Slot}, Pos=({X},{Y})...", inventorySlot, tileX, tileY);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildDropItemRequestPacket(_connectionManager.Connection.Output, tileX, tileY, inventorySlot));
                _logger.LogInformation("Drop item request sent: Slot={Slot}, Pos=({X},{Y}).", inventorySlot, tileX, tileY);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending drop item request for slot {Slot} at ({X},{Y}).", inventorySlot, tileX, tileY);
            }
        }

        /// <summary>
        /// 请求当前账号的角色列表。
        /// </summary>
        public async Task RequestCharacterListAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot request character list.");
                return;
            }

            _logger.LogInformation("Sending character list request...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildRequestCharacterListPacket(_connectionManager.Connection.Output));
                _logger.LogInformation("Character list request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending character list request.");
            }
        }

        /// <summary>
        /// 请求创建新角色。
        /// </summary>
        /// <param name="characterName">新角色的名称。</param>
        /// <param name="characterClass">新角色的职业。</param>
        public async Task SendCreateCharacterRequestAsync(string characterName, CharacterClassNumber characterClass)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot create character.");
                return;
            }

            _logger.LogInformation("Sending create character request: Name={Name}, Class={Class}...",
                characterName, characterClass);
            try
            {
                await _connectionManager.Connection.SendCreateCharacterAsync(characterName, characterClass);

                _logger.LogInformation("Create character request sent: Name={Name}, Class={Class}.",
                    characterName, characterClass);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending create character request for {Name}.", characterName);
            }
        }

        /// <summary>
        /// 请求删除角色。
        /// </summary>
        /// <param name="characterName">要删除的角色名称。</param>
        /// <param name="securityCode">安全码；未启用安全码时默认为空字符串。</param>
        public async Task SendDeleteCharacterRequestAsync(string characterName, string securityCode = "")
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot delete character.");
                return;
            }

            // 记录角色名称，供响应处理器使用。
            LastDeletedCharacterName = characterName;

            _logger.LogInformation("Sending delete character request: Name={Name}...", characterName);
            try
            {
                await _connectionManager.Connection.SendDeleteCharacterAsync(characterName, securityCode);

                _logger.LogInformation("Delete character request sent: Name={Name}.", characterName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending delete character request for {Name}.", characterName);
            }
        }

        /// <summary>
        /// 向其他玩家发送组队邀请。
        /// </summary>
        public async Task SendPartyInviteAsync(ushort targetPlayerId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send party invite.");
                return;
            }

            _logger.LogInformation("Sending party invite to player ID {PlayerId}", targetPlayerId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new PartyInviteRequest(_connectionManager.Connection.Output.GetMemory(PartyInviteRequest.Length).Slice(0, PartyInviteRequest.Length));
                    packet.TargetPlayerId = targetPlayerId;
                    return PartyInviteRequest.Length;
                });
                _logger.LogInformation("Party invite sent to player ID {PlayerId}", targetPlayerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending party invite to player ID {PlayerId}", targetPlayerId);
            }
        }

        /// <summary>
        /// 响应组队邀请。
        /// </summary>
        public async Task SendPartyResponseAsync(bool accepted, ushort requesterId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot respond to party invite.");
                return;
            }

            _logger.LogInformation("Sending party response: Accepted={Accepted}, RequesterId={Id}", accepted, requesterId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new PartyInviteResponse(_connectionManager.Connection.Output.GetMemory(PartyInviteResponse.Length).Slice(0, PartyInviteResponse.Length));
                    packet.Accepted = accepted;
                    packet.RequesterId = requesterId;
                    return PartyInviteResponse.Length;
                });
                _logger.LogInformation("Party response sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending party response.");
            }
        }

        /// <summary>
        /// 请求将玩家踢出队伍，或由当前玩家主动退出队伍。
        /// </summary>
        /// <param name="playerIndex">要踢出的玩家索引；传入自身索引表示退出队伍。</param>
        public async Task SendPartyKickRequestAsync(byte playerIndex)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send party kick request.");
                return;
            }

            _logger.LogInformation("Sending party kick request for player index {PlayerIndex}", playerIndex);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new PartyPlayerKickRequest(_connectionManager.Connection.Output.GetMemory(PartyPlayerKickRequest.Length).Slice(0, PartyPlayerKickRequest.Length));
                    packet.PlayerIndex = playerIndex;
                    return PartyPlayerKickRequest.Length;
                });
                _logger.LogInformation("Party kick request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending party kick request.");
            }
        }

        /// <summary>
        /// 请求当前队伍列表。
        /// </summary>
        public async Task RequestPartyListAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogWarning("Not connected — cannot request party list.");
                return;
            }

            _logger.LogTrace("Sending PartyListRequest..."); // Użyj LogTrace, aby nie zaśmiecać logów
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new PartyListRequest(_connectionManager.Connection.Output.GetMemory(PartyListRequest.Length).Slice(0, PartyListRequest.Length));
                    return PartyListRequest.Length;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending PartyListRequest packet.");
            }
        }

        /// <summary>
        /// 响应战盟加入邀请。
        /// </summary>
        public async Task SendGuildJoinResponseAsync(bool accepted, ushort requesterId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot respond to guild invite.");
                return;
            }

            _logger.LogInformation("Sending guild join response: Accepted={Accepted}, RequesterId={Id}", accepted, requesterId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new GuildJoinResponse(_connectionManager.Connection.Output.GetMemory(GuildJoinResponse.Length).Slice(0, GuildJoinResponse.Length));
                    packet.Accepted = accepted;
                    packet.RequesterId = requesterId;
                    return GuildJoinResponse.Length;
                });
                _logger.LogInformation("Guild join response sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending guild join response.");
            }
        }

        /// <summary>
        /// 响应交易请求。
        /// </summary>
        public async Task SendTradeResponseAsync(bool accepted)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot respond to trade request.");
                return;
            }

            _logger.LogInformation("Sending trade response: Accepted={Accepted}", accepted);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new TradeRequestResponse(_connectionManager.Connection.Output.GetMemory(TradeRequestResponse.Length).Slice(0, TradeRequestResponse.Length));
                    packet.TradeAccepted = accepted;
                    return TradeRequestResponse.Length;
                });
                _logger.LogInformation("Trade response sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending trade response.");
            }
        }

        /// <summary>
        /// 向其他玩家发送交易请求。
        /// </summary>
        public async Task SendTradeRequestAsync(ushort targetPlayerId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send trade request.");
                return;
            }

            _logger.LogInformation("Sending trade request to player ID {PlayerId}", targetPlayerId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new TradeRequest(_connectionManager.Connection.Output.GetMemory(TradeRequest.Length).Slice(0, TradeRequest.Length));
                    packet.PlayerId = targetPlayerId;
                    return TradeRequest.Length;
                });
                _logger.LogInformation("Trade request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending trade request.");
            }
        }

        /// <summary>
        /// 向其他玩家发送决斗开始请求。
        /// </summary>
        public async Task SendDuelStartRequestAsync(ushort targetPlayerId, string targetPlayerName)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send duel request.");
                return;
            }

            _logger.LogInformation("Sending duel request to player ID {PlayerId}", targetPlayerId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new DuelStartRequest(_connectionManager.Connection.Output.GetMemory(DuelStartRequest.Length).Slice(0, DuelStartRequest.Length));
                    packet.PlayerId = targetPlayerId;
                    packet.PlayerName = targetPlayerName ?? string.Empty;
                    return DuelStartRequest.Length;
                });
                _logger.LogInformation("Duel request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending duel request to player ID {PlayerId}", targetPlayerId);
            }
        }

        /// <summary>
        /// 向指定战盟盟主（目标玩家）发送加入战盟请求。
        /// </summary>
        public async Task SendGuildJoinRequestAsync(ushort guildMasterPlayerId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send guild join request.");
                return;
            }

            _logger.LogInformation("Sending guild join request to guild master ID {PlayerId}", guildMasterPlayerId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new GuildJoinRequest(_connectionManager.Connection.Output.GetMemory(GuildJoinRequest.Length).Slice(0, GuildJoinRequest.Length));
                    packet.GuildMasterPlayerId = guildMasterPlayerId;
                    return GuildJoinRequest.Length;
                });
                _logger.LogInformation("Guild join request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending guild join request to player ID {PlayerId}", guildMasterPlayerId);
            }
        }

        /// <summary>
        /// 请求查看其他玩家个人商店的道具列表。
        /// </summary>
        public async Task SendPlayerStoreListRequestAsync(ushort targetPlayerId, string targetPlayerName)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot request player store.");
                return;
            }

            _logger.LogInformation("Requesting player store list from player ID {PlayerId}", targetPlayerId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new PlayerShopItemListRequest(_connectionManager.Connection.Output.GetMemory(PlayerShopItemListRequest.Length).Slice(0, PlayerShopItemListRequest.Length));
                    packet.PlayerId = targetPlayerId;
                    packet.PlayerName = targetPlayerName ?? string.Empty;
                    return PlayerShopItemListRequest.Length;
                });
                _logger.LogInformation("Player store list request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting player store list from player ID {PlayerId}", targetPlayerId);
            }
        }

        /// <summary>
        /// 设置交易中的金币数量。
        /// </summary>
        public async Task SendTradeMoneyAsync(uint amount)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot set trade money.");
                return;
            }

            _logger.LogInformation("Setting trade money to {Amount}", amount);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new SetTradeMoney(_connectionManager.Connection.Output.GetMemory(SetTradeMoney.Length).Slice(0, SetTradeMoney.Length));
                    packet.Amount = amount;
                    return SetTradeMoney.Length;
                });
                _logger.LogInformation("Trade money set sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending trade money.");
            }
        }

        /// <summary>
        /// 切换交易确认按钮状态（勾选或取消勾选）。
        /// </summary>
        public async Task SendTradeButtonAsync(bool pressed)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot toggle trade button.");
                return;
            }

            _logger.LogInformation("Setting trade button to {State}", pressed ? "Pressed" : "Unpressed");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new TradeButtonStateChange(_connectionManager.Connection.Output.GetMemory(TradeButtonStateChange.Length).Slice(0, TradeButtonStateChange.Length));
                    packet.NewState = pressed
                        ? TradeButtonState.Checked
                        : TradeButtonState.Unchecked;
                    _logger.LogDebug("TradeButtonStateChange payload: NewState={NewState} ({NewStateValue})", packet.NewState, (byte)packet.NewState);
                    if (_logger.IsEnabled(LogLevel.Debug))
                    {
                        try
                        {
                            Memory<byte> bytes = packet;
                            _logger.LogDebug("Sending TradeButtonStateChange ({Length} bytes): {Bytes}", bytes.Length, Convert.ToHexString(bytes.Span));
                        }
                        catch (Exception ex)
                        {
                            _logger.LogDebug(ex, "Failed to log TradeButtonStateChange bytes.");
                        }
                    }
                    return TradeButtonStateChange.Length;
                });
                _logger.LogInformation("Trade button toggle sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending trade button toggle.");
            }
        }

        /// <summary>
        /// 取消当前交易。
        /// </summary>
        public async Task SendTradeCancelAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot cancel trade.");
                return;
            }

            _logger.LogInformation("Cancelling trade");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new TradeCancel(_connectionManager.Connection.Output.GetMemory(TradeCancel.Length).Slice(0, TradeCancel.Length));
                    if (_logger.IsEnabled(LogLevel.Debug))
                    {
                        try
                        {
                            Memory<byte> bytes = packet;
                            _logger.LogDebug("Sending TradeCancel ({Length} bytes): {Bytes}", bytes.Length, Convert.ToHexString(bytes.Span));
                        }
                        catch (Exception ex)
                        {
                            _logger.LogDebug(ex, "Failed to log TradeCancel bytes.");
                        }
                    }
                    return TradeCancel.Length;
                });
                _logger.LogInformation("Trade cancel sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending trade cancel.");
            }
        }

        /// <summary>
        /// 响应决斗请求。
        /// </summary>
        public async Task SendDuelResponseAsync(bool accepted, ushort requesterId, string requesterName)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot respond to duel request.");
                return;
            }

            _logger.LogInformation("Sending duel response: Accepted={Accepted}, RequesterId={Id}", accepted, requesterId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new DuelStartResponse(_connectionManager.Connection.Output.GetMemory(DuelStartResponse.Length).Slice(0, DuelStartResponse.Length));
                    packet.Response = accepted;
                    packet.PlayerId = requesterId;
                    packet.PlayerName = requesterName;
                    return DuelStartResponse.Length;
                });
                _logger.LogInformation("Duel response sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending duel response.");
            }
        }

        /// <summary>
        /// 请求停止当前正在进行的决斗。
        /// </summary>
        public async Task SendDuelStopRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send duel stop request.");
                return;
            }

            _logger.LogInformation("Sending duel stop request...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new DuelStopRequest(_connectionManager.Connection.Output.GetMemory(DuelStopRequest.Length).Slice(0, DuelStopRequest.Length));
                    return DuelStopRequest.Length;
                });
                _logger.LogInformation("Duel stop request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending duel stop request.");
            }
        }

        /// <summary>
        /// 请求以观战者身份加入决斗频道。
        /// </summary>
        public async Task SendDuelChannelJoinRequestAsync(byte channelId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send duel channel join request.");
                return;
            }

            _logger.LogInformation("Sending duel channel join request: ChannelId={ChannelId}", channelId);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new DuelChannelJoinRequest(_connectionManager.Connection.Output.GetMemory(DuelChannelJoinRequest.Length).Slice(0, DuelChannelJoinRequest.Length));
                    packet.ChannelId = channelId;
                    return DuelChannelJoinRequest.Length;
                });
                _logger.LogInformation("Duel channel join request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending duel channel join request.");
            }
        }

        /// <summary>
        /// 请求退出决斗频道观战模式。
        /// </summary>
        public async Task SendDuelChannelQuitRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send duel channel quit request.");
                return;
            }

            _logger.LogInformation("Sending duel channel quit request...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new DuelChannelQuitRequest(_connectionManager.Connection.Output.GetMemory(DuelChannelQuitRequest.Length).Slice(0, DuelChannelQuitRequest.Length));
                    return DuelChannelQuitRequest.Length;
                });
                _logger.LogInformation("Duel channel quit request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending duel channel quit request.");
            }
        }

        public async Task SendWarpCommandRequestAsync(ushort warpInfoIndex, uint commandKey = 0)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send warp command request.");
                return;
            }

            _logger.LogInformation("Sending Warp Command Request for index {WarpInfoIndex}...", warpInfoIndex);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new WarpCommandRequest(_connectionManager.Connection.Output.GetMemory(WarpCommandRequest.Length).Slice(0, WarpCommandRequest.Length));
                    packet.CommandKey = commandKey;
                    packet.WarpInfoIndex = warpInfoIndex;
                    return WarpCommandRequest.Length;
                });
                _logger.LogInformation("Warp Command Request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Warp Command Request.");
            }
        }

        /// <summary>
        /// 发送登出请求，告知服务端如何让客户端退出当前游戏会话。
        /// </summary>
        public async Task SendLogoutRequestAsync(LogOutType type)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send logout request.");
                return;
            }

            _logger.LogInformation("Sending logout request with type {Type}...", type);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildLogoutRequestPacket(_connectionManager.Connection.Output, type));
                _logger.LogInformation("Logout request ({Type}) sent.", type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending logout request ({Type}).", type);
            }
        }

        public async Task SendClientReadyAfterMapChangeAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send ClientReadyAfterMapChange.");
                return;
            }

            _logger.LogInformation("Sending ClientReadyAfterMapChange packet...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildClientReadyAfterMapChangePacket(_connectionManager.Connection.Output));
                _logger.LogInformation("ClientReadyAfterMapChange packet sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ClientReadyAfterMapChange packet.");
            }
        }

        /// <summary>
        /// 在游戏服务端选择指定角色。
        /// </summary>
        public async Task SelectCharacterAsync(string characterName)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot select character.");
                return;
            }

            _logger.LogInformation("Selecting character '{CharacterName}'...", characterName);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildSelectCharacterPacket(_connectionManager.Connection.Output, characterName));
                _logger.LogInformation("Character selection packet sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending character selection packet.");
            }
        }

        /// <summary>
        /// 请求瞬间移动（传送）到指定坐标。
        /// </summary>
        public async Task SendInstantMoveRequestAsync(byte x, byte y)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot move instantly.");
                return;
            }

            _logger.LogInformation("Sending instant move to ({X}, {Y})...", x, y);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildInstantMoveRequestPacket(_connectionManager.Connection.Output, x, y));
                _logger.LogInformation("Instant move request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending instant move request.");
            }
        }

        /// <summary>
        /// 发送包含指定朝向和动画编号的动画请求。
        /// </summary>
        public async Task SendAnimationRequestAsync(byte rotation, byte animationNumber)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send animation request.");
                return;
            }

            _logger.LogInformation(
                "Sending animation request (rotation={Rotation}, animation={AnimationNumber})...",
                rotation, animationNumber);

            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildAnimationRequestPacket(_connectionManager.Connection.Output, rotation, animationNumber));
                _logger.LogInformation("Animation request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending animation request.");
            }
        }

        /// <summary>
        /// 沿由方向步组成的路径发送行走请求。
        /// </summary>
        public async Task SendWalkRequestAsync(byte startX, byte startY, byte[] path)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send walk request.");
                return;
            }
            if (path == null || path.Length == 0)
            {
                _logger.LogWarning("Empty path — walk request not sent.");
                return;
            }

            _logger.LogInformation(
                "Sending walk request from ({StartX}, {StartY}) with {Steps} steps...",
                startX, startY, path.Length);

            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildWalkRequestPacket(
                        _connectionManager.Connection.Output,
                        startX, startY, path));
                _logger.LogInformation("Walk request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending walk request.");
            }
        }

        /// <summary>
        /// 向服务端发送普通攻击请求数据包。
        /// </summary>
        public async Task SendHitRequestAsync(ushort targetId, byte attackAnimation, byte lookingDirection)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send hit request.");
                return;
            }

            _logger.LogInformation(
                "Sending hit request for TargetID: {TargetId}, Anim: {Animation}, Dir: {Direction}...",
                targetId, attackAnimation, lookingDirection);

            try
            {
                await _connectionManager.Connection.SendHitRequestAsync(targetId, attackAnimation, lookingDirection);

                _logger.LogInformation("Hit request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending hit request.");
            }
        }

        /// <summary>
        /// 向服务端发送技能使用请求数据包。
        /// </summary>
        public async Task SendSkillRequestAsync(ushort skillId, ushort targetId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send skill request.");
                return;
            }

            _logger.LogInformation(
                "Sending skill request: SkillID={SkillId}, TargetID={TargetId}...",
                skillId, targetId);

            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildSkillRequestPacket(_connectionManager.Connection.Output, skillId, targetId));
                _logger.LogInformation("Skill request sent: SkillID={SkillId}, TargetID={TargetId}.", skillId, targetId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending skill request for skill {SkillId} on target {TargetId}.", skillId, targetId);
            }
        }

        /// <summary>
        /// 向服务端发送消耗道具请求数据包，例如药水、宝石等。
        /// </summary>
        public async Task SendConsumeItemRequestAsync(byte itemSlot, byte targetSlot = 0)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send consume item request.");
                return;
            }

            _logger.LogInformation(
                "Sending consume item request: ItemSlot={ItemSlot}, TargetSlot={TargetSlot}...",
                itemSlot, targetSlot);

            try
            {
                await _connectionManager.Connection.SendConsumeItemRequestAsync(itemSlot, targetSlot, default);

                _logger.LogInformation("Consume item request sent: ItemSlot={ItemSlot}, TargetSlot={TargetSlot}.", itemSlot, targetSlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending consume item request for slot {ItemSlot}.", itemSlot);
            }
        }

        /// <summary>
        /// 向服务端发送范围技能使用请求数据包，例如增益和范围攻击。
        /// </summary>
        public async Task SendAreaSkillRequestAsync(ushort skillId, byte targetX, byte targetY, byte rotation, ushort extraTargetId = 0, byte animationCounter = 0)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send area skill request.");
                return;
            }

            _logger.LogInformation(
                "Sending area skill request: SkillID={SkillId}, Position=({X},{Y}), Rotation={Rotation}...",
                skillId, targetX, targetY, rotation);

            try
            {
                await _connectionManager.Connection.SendAreaSkillAsync(skillId, targetX, targetY, rotation, extraTargetId, animationCounter);

                _logger.LogInformation("Area skill request sent: SkillID={SkillId}.", skillId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending area skill request for skill {SkillId}.", skillId);
            }
        }

        /// <summary>
        /// 向服务端发送范围技能命中数据包以结算伤害（Season 6+：C3 DB）。
        /// </summary>
        public async Task SendAreaSkillHitAsync(ushort skillId, byte targetX, byte targetY, byte hitCounter, IReadOnlyList<ushort> targetIds, byte animationCounter)
        {
            if (targetIds == null || targetIds.Count == 0)
                return;

            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send area skill hit.");
                return;
            }

            _logger.LogDebug(
                "Sending area skill hit: SkillID={SkillId}, Position=({X},{Y}), Targets={Count}, HitCounter={HitCounter}, AnimCounter={AnimCounter}...",
                skillId, targetX, targetY, targetIds.Count, hitCounter, animationCounter);

            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                    PacketBuilder.BuildAreaSkillHitPacket(_connectionManager.Connection.Output, skillId, targetX, targetY, hitCounter, targetIds, animationCounter));
                _logger.LogTrace("Area skill hit sent: SkillID={SkillId}, Targets={Count}.", skillId, targetIds.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending area skill hit for skill {SkillId}.", skillId);
            }
        }

        /// <summary>
        /// 请求提升角色的指定属性。
        /// </summary>
        /// <param name="attribute">要提升的属性。</param>
        public async Task SendIncreaseCharacterStatPointRequestAsync(CharacterStatAttribute attribute)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send stat increase request.");
                return;
            }

            _logger.LogInformation("Sending stat increase request for attribute: {Attribute}...", attribute);
            try
            {
                await _connectionManager.Connection.SendIncreaseCharacterStatPointAsync(attribute);
                _logger.LogInformation("Stat increase request sent for attribute: {Attribute}.", attribute);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending stat increase request for attribute {Attribute}.", attribute);
            }
        }

        /// <summary>
        /// 按网络 ID 请求拾取地面掉落物或金币。
        /// </summary>
        /// <returns>请求发送成功时返回 <see langword="true"/>，否则返回 <see langword="false"/>。</returns>
        public async Task<bool> SendPickupItemRequestAsync(ushort itemId, TargetProtocolVersion version)
        {
            ushort itemIdMasked = (ushort)(itemId & 0x7FFF);
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send pickup item request.");
                return false;
            }

            _logger.LogInformation("Sending pickup item request for itemId: {ItemId}...", itemIdMasked);
            try
            {
                // 根据协议版本直接使用 ConnectionExtensions。
                switch (version)
                {
                    case TargetProtocolVersion.Season6:
                    case TargetProtocolVersion.Version097:
                        await _connectionManager.Connection.SendPickupItemRequestAsync(itemIdMasked);
                        break;
                    case TargetProtocolVersion.Version075:
                        await _connectionManager.Connection.SendPickupItemRequest075Async(itemIdMasked);
                        break;
                }
                _logger.LogInformation("Pickup item request sent for itemId: {ItemId}.", itemIdMasked);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending pickup item request for itemId {ItemId}.", itemIdMasked);
                return false;
            }
        }

        /// <summary>
        /// 向服务端发送与指定 NPC 对话的请求，NPC 网络 ID 已做掩码处理。
        /// </summary>
        public async Task SendTalkToNpcRequestAsync(ushort npcNetworkId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send talk to NPC request.");
                return;
            }

            // 确保 ID 已完成掩码；服务端要求位于 0x7FFF 范围内。
            ushort masked = (ushort)(npcNetworkId & 0x7FFF);

            _logger.LogInformation("Sending TalkToNpcRequest for NPC {NpcId:X4}...", masked);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = TalkToNpcRequest.Length;
                    var packet = new TalkToNpcRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.NpcId = masked; // BigEndian is handled by the struct
                    return len;
                });
                _logger.LogInformation("TalkToNpcRequest sent for NPC {NpcId:X4}.", masked);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending TalkToNpcRequest for NPC {NpcId:X4}.", masked);
            }
        }

        /// <summary>
        /// 请求进入恶魔广场（Charon NPC）。
        /// </summary>
        /// <param name="squareLevel">恶魔广场等级索引，从 0 开始。</param>
        /// <param name="ticketInventoryIndex">恶魔邀请函的背包槽位索引（包含偏移 12），或 0xFF。</param>
        public async Task SendDevilSquareEnterRequestAsync(byte squareLevel, byte ticketInventoryIndex)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send Devil Square enter request.");
                return;
            }

            _logger.LogInformation("Sending DevilSquareEnterRequest: Level={Level}, TicketSlot={Slot}", squareLevel, ticketInventoryIndex);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = DevilSquareEnterRequest.Length;
                    var packet = new DevilSquareEnterRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.SquareLevel = squareLevel;
                    packet.TicketItemInventoryIndex = ticketInventoryIndex;
                    return len;
                });
                _logger.LogInformation("DevilSquareEnterRequest sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending DevilSquareEnterRequest.");
            }
        }

        /// <summary>
        /// 请求进入血色城堡。
        /// </summary>
        /// <param name="castleLevel">血色城堡等级（1-8）。</param>
        /// <param name="ticketInventoryIndex">血骨或大天使卷轴的背包槽位索引（包含偏移 12），或 0xFF。</param>
        public async Task SendBloodCastleEnterRequestAsync(byte castleLevel, byte ticketInventoryIndex)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send Blood Castle enter request.");
                return;
            }

            _logger.LogInformation("Sending BloodCastleEnterRequest: Level={Level}, TicketSlot={Slot}", castleLevel, ticketInventoryIndex);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = BloodCastleEnterRequest.Length;
                    var packet = new BloodCastleEnterRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.CastleLevel = castleLevel;
                    packet.TicketItemInventoryIndex = ticketInventoryIndex;
                    return len;
                });
                _logger.LogInformation("BloodCastleEnterRequest sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending BloodCastleEnterRequest.");
            }
        }

        /// <summary>
        /// 请求旧版任务状态列表（C1 A0）。原版客户端在进入游戏世界后发送该请求。
        /// </summary>
        public async Task RequestLegacyQuestStateListAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot request legacy quest state list.");
                return;
            }

            _logger.LogInformation("Requesting LegacyQuestStateList (0xA0) ...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = LegacyQuestStateRequest.Length;
                    _ = new LegacyQuestStateRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending LegacyQuestStateRequest (0xA0).");
            }
        }

        /// <summary>
        /// 发送旧版任务进度请求（C1 A2）。SourceMain5.2 通过发送 NewState=1 推进进度。
        /// </summary>
        public async Task SendLegacyQuestProceedRequestAsync(byte questNumber)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send legacy quest proceed request.");
                return;
            }

            _logger.LogInformation("Sending LegacyQuestStateSetRequest (0xA2): QuestNumber={QuestNumber}", questNumber);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = LegacyQuestStateSetRequest.Length;
                    var packet = new LegacyQuestStateSetRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.QuestNumber = questNumber;
                    packet.NewState = (LegacyQuestState)1;
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending LegacyQuestStateSetRequest (0xA2).");
            }
        }

        /// <summary>
        /// 在第三次转职任务期间发送 EnterOnWerewolfRequest（C1 D0 07）进入巴卡斯兵营。
        /// </summary>
        public async Task SendEnterOnWerewolfRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send EnterOnWerewolfRequest.");
                return;
            }

            _logger.LogInformation("Sending EnterOnWerewolfRequest (0xD0/0x07) ...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = EnterOnWerewolfRequest.Length;
                    _ = new EnterOnWerewolfRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending EnterOnWerewolfRequest.");
            }
        }

        /// <summary>
        /// 在第三次转职任务期间发送 EnterOnGatekeeperRequest（C1 D0 08）进入巴卡斯避难所。
        /// </summary>
        public async Task SendEnterOnGatekeeperRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send EnterOnGatekeeperRequest.");
                return;
            }

            _logger.LogInformation("Sending EnterOnGatekeeperRequest (0xD0/0x08) ...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = EnterOnGatekeeperRequest.Length;
                    _ = new EnterOnGatekeeperRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending EnterOnGatekeeperRequest.");
            }
        }

        /// <summary>
        /// 向服务端发送关闭 NPC 对话框的请求。
        /// </summary>
        public async Task SendCloseNpcRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send close NPC request.");
                return;
            }

            _logger.LogInformation("Sending CloseNpcRequest (0x31) ...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = CloseNpcRequest.Length;
                    var packet = new CloseNpcRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    return len;
                });
                _logger.LogInformation("CloseNpcRequest sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending CloseNpcRequest.");
            }
        }

        /// <summary>
        /// 发送带有合成类型 ID 的混沌机器合成请求（C1 86）。
        /// </summary>
        public async Task SendChaosMachineMixRequestAsync(int mixType, byte socketSlot)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send chaos machine mix request.");
                return;
            }

            _logger.LogInformation("Sending ChaosMachineMixRequest: MixType={MixType}, SocketSlot={SocketSlot}", mixType, socketSlot);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = ChaosMachineMixRequest.Length;
                    var packet = new ChaosMachineMixRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.MixType = (ChaosMachineMixRequest.ChaosMachineMixType)mixType;
                    packet.SocketSlot = socketSlot;
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ChaosMachineMixRequest.");
            }
        }

        /// <summary>
        /// 发送 CraftingDialogCloseRequest（C1 87），通知服务端制作对话框已关闭。
        /// </summary>
        public async Task SendCraftingDialogCloseRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send crafting dialog close request.");
                return;
            }

            _logger.LogInformation("Sending CraftingDialogCloseRequest (0x87) ...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = CraftingDialogCloseRequest.Length;
                    _ = new CraftingDialogCloseRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    return len;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending CraftingDialogCloseRequest.");
            }
        }

        /// <summary>
        /// 请求在背包与仓库之间转移金币。
        /// </summary>
        public async Task SendVaultMoveMoneyAsync(VaultMoveMoneyRequest.VaultMoneyMoveDirection direction, uint amount)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot move vault money.");
                return;
            }

            _logger.LogInformation("Sending VaultMoveMoneyRequest: Direction={Direction}, Amount={Amount}", direction, amount);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new VaultMoveMoneyRequest(_connectionManager.Connection.Output.GetMemory(VaultMoveMoneyRequest.Length).Slice(0, VaultMoveMoneyRequest.Length));
                    packet.Direction = direction;
                    packet.Amount = amount;
                    return VaultMoveMoneyRequest.Length;
                });
                _logger.LogInformation("VaultMoveMoneyRequest sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending VaultMoveMoneyRequest.");
            }
        }

        /// <summary>
        /// 请求购买 NPC 商店中的指定槽位。
        /// </summary>
        public async Task SendBuyItemFromNpcRequestAsync(byte shopSlot)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send buy item request.");
                return;
            }

            _logger.LogInformation("Sending BuyItemFromNpcRequest for slot {Slot}...", shopSlot);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = BuyItemFromNpcRequest.Length;
                    var packet = new BuyItemFromNpcRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.ItemSlot = shopSlot;
                    return len;
                });
                _logger.LogInformation("BuyItemFromNpcRequest sent for slot {Slot}.", shopSlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending BuyItemFromNpcRequest for slot {Slot}.", shopSlot);
            }
        }

        /// <summary>
        /// 请求将背包中的道具出售给当前打开的 NPC 商人。
        /// </summary>
        public async Task SendSellItemToNpcRequestAsync(byte inventorySlot)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send sell item request.");
                return;
            }

            _logger.LogInformation("Sending SellItemToNpcRequest for inv slot {Slot}...", inventorySlot);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = SellItemToNpcRequest.Length;
                    var packet = new SellItemToNpcRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.ItemSlot = inventorySlot;
                    return len;
                });
                _logger.LogInformation("SellItemToNpcRequest sent for slot {Slot}.", inventorySlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending SellItemToNpcRequest for inv slot {Slot}.", inventorySlot);
            }
        }

        /// <summary>
        /// 按对应协议版本的数据包格式发送背包道具移动请求（背包内拖放）。
        /// </summary>
        /// <param name="fromSlot">源槽位索引，包含服务端偏移。</param>
        /// <param name="toSlot">目标槽位索引，包含服务端偏移。</param>
        /// <param name="version">目标协议版本。</param>
        /// <param name="itemData">Season 6 的原始道具数据（预期为 12 字节）；其他版本可省略。</param>
        public async Task SendItemMoveRequestAsync(byte fromSlot, byte toSlot, TargetProtocolVersion version, byte[] itemData)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send item move request.");
                return;
            }

            const ItemStorageKind store = ItemStorageKind.Inventory;

            try
            {
                switch (version)
                {
                    case TargetProtocolVersion.Season6:
                        if (itemData == null || itemData.Length < 12)
                        {
                            _logger.LogWarning("Season6 item move missing 12-byte item data. Falling back to extended packet.");
                            await _connectionManager.Connection.SendAsync(() =>
                                PacketBuilder.BuildItemMoveRequestExtendedPacket(
                                    _connectionManager.Connection.Output, store, fromSlot, store, toSlot));
                        }
                        else
                        {
                            await _connectionManager.Connection.SendAsync(() =>
                                PacketBuilder.BuildItemMoveRequestPacket(
                                    _connectionManager.Connection.Output, store, fromSlot, itemData, store, toSlot));
                        }
                        break;

                    case TargetProtocolVersion.Version097:
                    case TargetProtocolVersion.Version075:
                    default:
                        await _connectionManager.Connection.SendAsync(() =>
                            PacketBuilder.BuildItemMoveRequestExtendedPacket(
                                _connectionManager.Connection.Output, store, fromSlot, store, toSlot));
                        break;
                }

                _logger.LogInformation("Item move request sent: {From} -> {To}", fromSlot, toSlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending item move request from {From} to {To}.", fromSlot, toSlot);
            }
        }

        /// <summary>
        /// 在任意存储空间之间移动道具，例如背包 ↔ 仓库或仓库 ↔ 仓库。
        /// </summary>
        public async Task SendStorageItemMoveAsync(
            ItemStorageKind fromStorage,
            byte fromSlot,
            ItemStorageKind toStorage,
            byte toSlot,
            TargetProtocolVersion version,
            byte[] itemData)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send storage item move request.");
                return;
            }

            try
            {
                switch (version)
                {
                    case TargetProtocolVersion.Season6:
                        bool hasItemData = itemData != null && itemData.Length >= 12;
                        _logger.LogDebug("Storage move (S6) using {PacketType}: {FromStore}[{From}] -> {ToStore}[{To}]",
                            hasItemData ? "ItemMoveRequest" : "ItemMoveRequestExtended",
                            fromStorage, fromSlot, toStorage, toSlot);

                        if (!hasItemData)
                        {
                            await _connectionManager.Connection.SendAsync(() =>
                                PacketBuilder.BuildItemMoveRequestExtendedPacket(
                                    _connectionManager.Connection.Output,
                                    fromStorage, fromSlot, toStorage, toSlot));
                        }
                        else
                        {
                            await _connectionManager.Connection.SendAsync(() =>
                                PacketBuilder.BuildItemMoveRequestPacket(
                                    _connectionManager.Connection.Output,
                                    fromStorage, fromSlot, itemData, toStorage, toSlot));
                        }
                        break;

                    default:
                        await _connectionManager.Connection.SendAsync(() =>
                            PacketBuilder.BuildItemMoveRequestExtendedPacket(
                                _connectionManager.Connection.Output,
                                fromStorage, fromSlot, toStorage, toSlot));
                        break;
                }

                _logger.LogInformation("Storage item move sent: {FromStore}[{From}] -> {ToStore}[{To}]",
                    fromStorage, fromSlot, toStorage, toSlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending storage item move {FromStore}[{From}] -> {ToStore}[{To}]",
                    fromStorage, fromSlot, toStorage, toSlot);
            }
        }

        public async Task SendEnterGateRequestAsync(ushort gateId, byte teleportTargetX = 0, byte teleportTargetY = 0)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected — cannot send enter gate request.");
                return;
            }

            if (gateId == 0 && (teleportTargetX != 0 || teleportTargetY != 0))
            {
                _logger.LogInformation("Sending teleport request to ({X},{Y})...", teleportTargetX, teleportTargetY);
            }
            else
            {
                _logger.LogInformation("Sending enter gate request for gate {GateId}...", gateId);
            }
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new EnterGateRequest(_connectionManager.Connection.Output.GetMemory(EnterGateRequest.Length).Slice(0, EnterGateRequest.Length));
                    packet.GateNumber = gateId;
                    packet.TeleportTargetX = teleportTargetX;
                    packet.TeleportTargetY = teleportTargetY;
                    return EnterGateRequest.Length;
                });
                if (gateId == 0 && (teleportTargetX != 0 || teleportTargetY != 0))
                {
                    _logger.LogInformation("Teleport request sent to ({X},{Y}).", teleportTargetX, teleportTargetY);
                }
                else
                {
                    _logger.LogInformation("Enter gate request sent for gate {GateId}.", gateId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending enter gate request for gate {GateId}.", gateId);
            }
        }

        /// <summary>
        /// 向 NPC 请求施加增益效果。
        /// 必须先通过 SendTalkToNpcRequestAsync 打开 NPC 对话框，再调用此方法。
        /// </summary>
        public async Task SendNpcBuffRequestAsync()
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send NPC buff request.");
                return;
            }

            _logger.LogInformation("Sending NPC buff request...");
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var packet = new NpcBuffRequest(_connectionManager.Connection.Output.GetMemory(NpcBuffRequest.Length).Slice(0, NpcBuffRequest.Length));
                    return NpcBuffRequest.Length;
                });
                _logger.LogInformation("NPC buff request sent.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending NPC buff request.");
            }
        }

        /// <summary>
        /// 发送从精灵士兵 NPC 获取增益效果的完整流程：
        /// 1. 打开 NPC 对话框（TalkToNpcRequest）。
        /// 2. 请求施加增益（NpcBuffRequest）。
        /// </summary>
        /// <param name="npcId">精灵士兵 NPC 的网络 ID。</param>
        public async Task SendElfSoldierBuffSequenceAsync(ushort npcId)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send Elf Soldier buff sequence.");
                return;
            }

            _logger.LogInformation("Sending Elf Soldier buff sequence for NPC ID {NpcId}...", npcId);

            // 第 1 步：打开 NPC 对话框。
            await SendTalkToNpcRequestAsync(npcId);

            // 第 2 步：短暂等待，确保对话框请求得到处理。
            await Task.Delay(100);

            // 第 3 步：请求施加增益。
            await SendNpcBuffRequestAsync();

            // 第 4 步：关闭 NPC 对话框。
            await SendCloseNpcRequestAsync();

            _logger.LogInformation("Elf Soldier buff sequence completed for NPC ID {NpcId}.", npcId);
        }

        /// <summary>
        /// 向服务端发送修理道具请求（C1 34）。
        /// </summary>
        /// <param name="inventorySlot">待修理道具的背包槽位；使用 0xFF 表示“全部修理”。</param>
        /// <param name="isSelfRepair">从背包直接修理时为 <see langword="true"/>（费用为 2.5 倍）；使用 NPC 商店修理时为 <see langword="false"/>。</param>
        public async Task SendRepairItemRequestAsync(byte inventorySlot, bool isSelfRepair)
        {
            if (!_connectionManager.IsConnected)
            {
                _logger.LogError("Not connected - cannot send repair item request.");
                return;
            }

            _logger.LogInformation("Sending RepairItemRequest for slot {Slot}, selfRepair={SelfRepair}...", inventorySlot, isSelfRepair);
            try
            {
                await _connectionManager.Connection.SendAsync(() =>
                {
                    var len = RepairItemRequest.Length;
                    var packet = new RepairItemRequest(_connectionManager.Connection.Output.GetMemory(len).Slice(0, len));
                    packet.ItemSlot = inventorySlot;
                    packet.IsSelfRepair = isSelfRepair;
                    return len;
                });
                _logger.LogInformation("RepairItemRequest sent for slot {Slot}.", inventorySlot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending RepairItemRequest for slot {Slot}.", inventorySlot);
            }
        }
    }
}
