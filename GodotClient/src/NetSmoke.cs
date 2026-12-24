// GodotClient/src/NetSmoke.cs
// 试验验证：证明 S6 协议栈（MUnique.OpenMU.Network + Pipelines）可在 Godot 运行时内工作。
// 两个本地测试桩使用线协议通信：
//   ConnectServer：Hello -> ServerListRequest -> ServerListResponse。
//   GameServer（加密）：Hello -> LoginLongPassword（通过 SimpleModulus+Xor32 管线发送
//   XOR3 凭据）-> LoginResponse -> CharacterListRequest -> 返回含两条角色的 CharacterList。
//   客户端使用真实流程相同的组件（MuNetworkClient/MuConnectionManager）解析全部数据。

using System;
using System.Buffers;
using System.Buffers.Binary;
using System.IO.Pipelines;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using Microsoft.Extensions.Logging.Abstractions;
using MUnique.OpenMU.Network;
using MUnique.OpenMU.Network.Packets.ConnectServer;
using MUnique.OpenMU.Network.Xor;
using Pipelines.Sockets.Unofficial;

namespace MuGodotClient
{
    public static class NetSmoke
    {
        public static async Task RunAsync()
        {
            bool success = false;
            try
            {
                success = OS.GetEnvironment("MU_SPIKE_LIVE") == "1"
                    ? await RunLiveTestAsync()
                    : await RunStubTestAsync();
            }
            catch (Exception ex)
            {
                GD.PushError($"network smoke failed: {ex}");
            }
            finally
            {
                Net.GameSession.Reset();
                if (Engine.GetMainLoop() is SceneTree tree)
                    tree.Quit(success ? 0 : 1);
            }
        }

        private static async Task<bool> RunStubTestAsync()
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            var stub = RunConnectServerStub(timeout.Token);
            if (stub.IsFaulted)
                await stub;

            // 客户端侧现在使用真实移植组件：MuNetworkClient -> MuConnectionManager + MuPacketRouter。
            await using var client = new Net.MuNetworkClient();
            var received = new TaskCompletionSource<string[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            var serverLines = new System.Collections.Generic.List<string>();
            client.Log += msg =>
            {
                GD.Print($"net: {msg}");
                if (msg.StartsWith("server "))
                {
                    // 第一个解析到的服务器列表条目完成等待（后续 TrySetResult 调用为空操作）。
                    serverLines.Add(msg);
                    received.TrySetResult(serverLines.ToArray());
                }
            };

            var ok = await client.ConnectConnectServerAsync("127.0.0.1", 44405);
            if (!ok)
            {
                GD.PushError("net smoke: connect failed");
                return false;
            }

            var servers = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (servers.Length == 0)
            {
                GD.PushError("net smoke: no server list received");
                return false;
            }

            await stub;

            // 共享核心使用验证：在 Godot 内使用 Client.Core 的状态层。
            // CharacterState 需要 ILoggerFactory；优先使用宿主注入 CoreRuntime 的工厂
            // （Main._Ready），否则回退到空日志器。
            var loggerFactory = Client.Main.CoreRuntime.AppLoggerFactory ?? NullLoggerFactory.Instance;
            var state = new Client.Main.Core.Client.CharacterState(loggerFactory);
            var scope = new Client.Main.Core.Client.ScopeManager(loggerFactory, state);
            scope.AddOrUpdatePlayerInScope(0x1101, 0x1101, 128, 60, "SmokeTester");
            int players = scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Count();
            GD.Print($"core: CharacterState loaded (hp={state.CurrentHealth}/{state.MaximumHealth}, scope players={players})");
            GD.Print("net smoke: connect-server PASS");

            // ── GameServer 登录冒烟：端到端加密管线 ──
            if (!await RunGameServerLoginSmokeAsync(timeout.Token))
                return false;

            // ── 音频冒烟：合成正弦波 WAV 经管线解码并播放；文件缺失时降级为日志。 ──
            string tonePath = System.IO.Path.ChangeExtension(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString()), ".wav");
            MuAudio.PlayBgm(System.IO.Path.ChangeExtension(tonePath, ".mp3"));
            try
            {
                WriteSineWav(tonePath, 440, 0.1);
                MuAudio.PlaySfx(tonePath);
            }
            finally
            {
                System.IO.File.Delete(tonePath);
            }
            await Task.Delay(300);
            GD.Print("audio smoke: sine played, missing bgm skipped");

            GD.Print("net smoke: PASS");

            return true;
        }

        // 为音频冒烟测试合成 16 位单声道 PCM 正弦波 WAV。
        private static void WriteSineWav(string path, int frequency, double seconds)
        {
            const int rate = 22050;
            int count = (int)(rate * seconds);
            var data = new byte[44 + count * 2];
            System.Text.Encoding.ASCII.GetBytes("RIFF").CopyTo(data, 0);
            int riffSize = 36 + count * 2;
            data[4] = (byte)riffSize; data[7] = (byte)(riffSize >> 24);
            System.Text.Encoding.ASCII.GetBytes("WAVEfmt ").CopyTo(data, 8);
            int fmtSize = 16;
            data[16] = (byte)fmtSize;
            data[20] = 1;  // PCM
            data[22] = 1;  // 单声道
            data[24] = (byte)(rate & 0xFF); data[25] = (byte)((rate >> 8) & 0xFF); data[26] = (byte)((rate >> 16) & 0xFF); data[27] = (byte)((rate >> 24) & 0xFF);
            int byteRate = rate * 2;
            data[28] = (byte)(byteRate & 0xFF); data[29] = (byte)((byteRate >> 8) & 0xFF); data[30] = (byte)((byteRate >> 16) & 0xFF); data[31] = (byte)((byteRate >> 24) & 0xFF);
            data[32] = 2;  // 块对齐
            data[34] = 16; // 位深
            System.Text.Encoding.ASCII.GetBytes("data").CopyTo(data, 36);
            data[40] = (byte)(count * 2); data[43] = (byte)((count * 2) >> 24);
            for (int i = 0; i < count; i++)
            {
                short sample = (short)(System.Math.Sin(2 * System.Math.PI * frequency * i / rate) * 12000);
                data[44 + i * 2] = (byte)sample;
                data[45 + i * 2] = (byte)(sample >> 8);
            }
            System.IO.File.WriteAllBytes(path, data);
        }

        private static async Task<bool> RunGameServerLoginSmokeAsync(CancellationToken ct)
        {
            var stub = RunGameServerStub(ct);
            if (stub.IsFaulted)
                await stub;

            await using var client = new Net.MuNetworkClient();
            var loginReceived = new TaskCompletionSource<MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var rosterReceived = new TaskCompletionSource<Net.RosterEntry[]>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            client.LoginResultReceived += result => loginReceived.TrySetResult(result);
            client.CharacterListReceived += roster => rosterReceived.TrySetResult(roster.ToArray());

            // 游戏内处理器驱动真实的 CharacterState + ScopeManager，与进入世界后的游戏场景完全一致。
            Net.GameSession.BindClient(client, 1);
            var worldState = Net.GameSession.State;
            var worldScope = Net.GameSession.Scope;

            if (!await client.ConnectGameServerAsync("127.0.0.1", 55901))
            {
                GD.PushError("gs smoke: game-server connect failed");
                return false;
            }

            await client.SendGameServerLoginAsync("smoketest", "smokepass"); // MU 账号长度 ≤10 个字符
            var login = await loginReceived.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (login != MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult.Okay)
            {
                GD.PushError($"gs smoke: login rejected: {login}");
                return false;
            }
            GD.Print("gs: login Okay (XOR3 credentials decrypted by stub)");

            await client.RequestCharacterListAsync();
            var roster = await rosterReceived.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (roster.Length != 2
                || roster[0].Name != "StubKnight" || roster[0].Class != MUnique.OpenMU.Network.Packets.CharacterClassNumber.DarkKnight || roster[0].Level != 42
                || roster[1].Name != "StubElf" || roster[1].Class != MUnique.OpenMU.Network.Packets.CharacterClassNumber.FairyElf || roster[1].Level != 7)
            {
                GD.PushError($"gs smoke: roster mismatch: {string.Join(", ", roster.Select(r => $"{r.Name}/{r.Class}/Lv{r.Level}"))}");
                return false;
            }
            GD.Print($"gs: roster parsed: {string.Join(", ", roster.Select(r => $"{r.Name}({r.Class} Lv{r.Level})"))}");

            // 测试桩在连接时先问候，仅在选角后才发送生成信息。
            await client.SendSelectCharacterAsync("StubKnight");
            await Net.GameSession.WaitForWorldAsync(TimeSpan.FromSeconds(3));
            if (worldState.Id != 0x1122 || worldState.CurrentHealth != 888
                || worldState.MaximumHealth != 999 || worldState.CurrentMana != 333 || worldState.MaximumMana != 444
                || worldState.Experience != 12_345_678 || worldState.ExperienceForNextLevel != 20_000_000
                || worldState.MapId != 2 || worldState.PositionX != 0 || worldState.PositionY != 0)
            {
                GD.PushError($"gs smoke: in-world state mismatch: id={worldState.Id:X4} hp={worldState.CurrentHealth}/{worldState.MaximumHealth} mp={worldState.CurrentMana}/{worldState.MaximumMana} exp={worldState.Experience}/{worldState.ExperienceForNextLevel} map={worldState.MapId}");
                return false;
            }
            GD.Print($"gs: in-world state driven by server: id={worldState.Id:X4} hp={worldState.CurrentHealth}/{worldState.MaximumHealth} mp={worldState.CurrentMana}/{worldState.MaximumMana} exp={worldState.Experience}");

            // 视野填充数据也必须进入共享 ScopeManager。
            var scopeDeadline = System.Environment.TickCount64 + 3000;
            int scopePlayers = 0, scopeNpcs = 0;
            while (System.Environment.TickCount64 < scopeDeadline)
            {
                await Task.Delay(100);
                scopePlayers = worldScope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Count();
                scopeNpcs = worldScope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc).Count();
                if (scopePlayers >= 1 && scopeNpcs >= 1)
                    break;
            }
            var player = worldScope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player)
                .Cast<Client.Main.Core.Models.PlayerScopeObject>().FirstOrDefault();
            var npc = worldScope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc)
                .Cast<Client.Main.Core.Models.NpcScopeObject>().FirstOrDefault();
            var look = AppearanceDecoder.Decode(player.AppearanceData.Span);
            if (scopePlayers != 1 || scopeNpcs != 1 || player?.Name != "Wiz" || player.PositionX != 136
                || npc?.TypeNumber != 8 || npc.PositionY != 124
                || look.CharacterClassNumber != 1 || look.Helm != 2 || look.Armor != 3
                || look.Pants != 4 || look.Gloves != 5 || look.Boots != 6 || look.RightHand != -1)
            {
                GD.PushError($"gs smoke: scope mismatch: players={scopePlayers}('{player?.Name}'@{player?.PositionX},{player?.PositionY}) npcs={scopeNpcs}(type={npc?.TypeNumber}@{npc?.PositionX},{npc?.PositionY}) look=class{look.CharacterClassNumber}/H{look.Helm}/A{look.Armor}/P{look.Pants}/G{look.Gloves}/B{look.Boots}");
                return false;
            }
            GD.Print($"gs: scope driven by server: player '{player.Name}'@({player.PositionX},{player.PositionY}) look=class{look.CharacterClassNumber}/H{look.Helm}/A{look.Armor}/P{look.Pants}/G{look.Gloves}/B{look.Boots}, npc type={npc.TypeNumber}@({npc.PositionX},{npc.PositionY})");

            // 视野玩家必须到达行走目标地块。视野键为掩码 ID（0x8001 & 0x7FFF == 0x0001）。
            const ushort maskedPlayer = 0x8001 & 0x7FFF;
            var walkDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < walkDeadline
                   && worldScope.GetScopeObjectByMaskedId(maskedPlayer) is { } moved && (moved.PositionX != 138 || moved.PositionY != 132))
            {
                await Task.Delay(100);
            }
            if (worldScope.GetScopeObjectByMaskedId(maskedPlayer) is not { PositionX: 138, PositionY: 132 })
            {
                var p = worldScope.GetScopeObjectByMaskedId(maskedPlayer);
                GD.PushError($"gs smoke: walk sync mismatch: player still at ({p?.PositionX},{p?.PositionY})");
                return false;
            }
            GD.Print("gs: scope walk synced: player 'Wiz' now at (138,132)");

            // 聊天行必须通过静态事件解码到达。
            var chats = new System.Collections.Generic.List<(byte, string)>();
            Net.GameSession.ChatMessageReceived += (t, s) => chats.Add((t, s));
            var chatDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < chatDeadline && chats.Count < 2)
                await Task.Delay(100);
            if (chats.Count < 2 || chats[0].Item1 != 0 || chats[0].Item2 != "Welcome to the MU Godot rebuild!"
                || chats[1].Item1 != 1 || chats[1].Item2 != "Wiz: hello from the encrypted stub")
            {
                GD.PushError($"gs smoke: chat mismatch: {string.Join(" | ", chats)}");
                return false;
            }
            GD.Print($"gs: chat decoded: [{chats[0].Item1}] {chats[0].Item2}");

            // 背包道具必须写入共享 CharacterState。
            var invDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < invDeadline && worldState.GetInventoryItems().Count < 2)
                await Task.Delay(100);
            var invItems = worldState.GetInventoryItems();
            if (invItems.Count != 2 || !invItems.ContainsKey(12) || !invItems.ContainsKey(20)
                || invItems[12].Length != 12 || invItems[12][0] != 1
                || (invItems[20][5] >> 4) != 14)
            {
                GD.PushError($"gs smoke: inventory mismatch: {string.Join(", ", invItems.Keys)}");
                return false;
            }
            GD.Print($"gs: inventory decoded: slots {string.Join(",", invItems.Keys)} (sword #1, potion g14)");

            // 在触发物品移动之前订阅技能列表与商店列表：测试桩会在本协程恢复前
            // 一次性连续发送确认、技能与商品列表。
            Net.GameSession.StoreItem[]? storeWares = null;
            Net.GameSession.StoreListReceived += wares => storeWares = wares.ToArray();

            // 物品移动往返：将剑从 12 拖到 13（与 UI 操作一致），测试桩用 0x24 确认，状态必须同步。
            worldState.StashPendingInventoryMove(12, 13);
            await client.SendItemMoveRequestAsync(12, 13, invItems[12]);
            var moveDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < moveDeadline)
            {
                await Task.Delay(100);
                var current = worldState.GetInventoryItems();
                if (current.ContainsKey(13) && !current.ContainsKey(12))
                    break;
            }
            var afterMove = worldState.GetInventoryItems();
            if (!afterMove.ContainsKey(13) || afterMove.ContainsKey(12) || afterMove[13][0] != 1)
            {
                GD.PushError($"gs smoke: item move mismatch: slots={string.Join(",", afterMove.Keys)}");
                return false;
            }
            GD.Print("gs: item move confirmed by server: sword now in slot 13");

            // 即使没有场景订阅者，会话也必须保留技能列表。
            var skillDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < skillDeadline && Net.GameSession.Skills.Count == 0)
                await Task.Delay(100);
            var decodedSkills = Net.GameSession.Skills;
            if (decodedSkills.Count != 2
                || decodedSkills[0].SkillNumber != 1 || decodedSkills[0].Level != 0
                || decodedSkills[1].SkillNumber != 6 || decodedSkills[1].Level != 2
                || decodedSkills[1].QuickSlotIndex != 1)
            {
                GD.PushError($"gs smoke: skill list mismatch: {string.Join(",", decodedSkills.Select(s => $"{s.QuickSlotIndex}/{s.SkillNumber}/L{s.Level}"))}");
                return false;
            }
            GD.Print($"gs: skills decoded: #{decodedSkills[0].SkillNumber} Lv{decodedSkills[0].Level}, #{decodedSkills[1].SkillNumber} Lv{decodedSkills[1].Level}");

            // 商店列表（已在上方连续发送前订阅）；购买商店槽位 0 必须把剑放入背包槽位 30 并更新 Zen。
            var storeDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < storeDeadline && storeWares == null)
                await Task.Delay(100);
            if (storeWares == null || storeWares.Length != 2)
            {
                GD.PushError($"gs smoke: store list mismatch: {storeWares?.Length.ToString() ?? "null"}");
                return false;
            }
            GD.Print($"gs: store decoded: {storeWares.Length} wares");

            await client.SendBuyItemRequestAsync(0);
            var buyDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < buyDeadline)
            {
                await Task.Delay(100);
                var current = worldState.GetInventoryItems();
                if (current.ContainsKey(30) && worldState.InventoryZen == 3000)
                    break;
            }
            var boughtItems = worldState.GetInventoryItems();
            if (!boughtItems.ContainsKey(30) || boughtItems[30][0] != 2 || worldState.InventoryZen != 3000)
            {
                GD.PushError($"gs smoke: buy mismatch: slot30={boughtItems.ContainsKey(30)} zen={worldState.InventoryZen}");
                return false;
            }
            GD.Print($"gs: buy confirmed: sword #2 in slot 30, zen={worldState.InventoryZen}");

            await stub;
            if (worldScope.GetScopeObjectByMaskedId(0x0002) != null)
                throw new InvalidOperationException("The NPC should leave scope after MapObjectOutOfScope.");
            return true;
        }


        /// <summary>针对真实 OpenMU 的完整在线往返：ConnectServer 列表 → 连接信息 → 加密 GameServer 登录 → 真实角色列表 → 进入世界 → 服务端驱动状态与视野。</summary>
        private static async Task<bool> RunLiveTestAsync()
        {
            string username = OS.GetEnvironment("MU_LOGIN_USERNAME");
            string password = OS.GetEnvironment("MU_LOGIN_PASSWORD");
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                throw new InvalidOperationException("The live smoke needs MU_LOGIN_USERNAME and MU_LOGIN_PASSWORD.");
            string host = OS.GetEnvironment("MU_CONNECT_HOST");
            if (string.IsNullOrWhiteSpace(host))
                host = "127.0.0.1";
            int port = int.TryParse(OS.GetEnvironment("MU_CONNECT_PORT"), out int configuredPort) ? configuredPort : 44405;

            await using var client = new Net.MuNetworkClient();

            client.Log += msg => GD.Print($"net: {msg}");

            // 1. ConnectServer：获取游戏服务器列表。
            var listReceived = new TaskCompletionSource<Net.ServerEntry[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.ServerListReceived += entries => listReceived.TrySetResult(entries.ToArray());
            if (!await client.ConnectConnectServerAsync(host, port))
            {
                GD.PushError("live: connect-server unreachable");
                return false;
            }
            var servers = await listReceived.Task.WaitAsync(TimeSpan.FromSeconds(10));
            if (servers.Length == 0)
                throw new InvalidOperationException("The ConnectServer returned an empty game server list.");
            GD.Print($"live: {servers.Length} game servers listed (first: {servers[0].ServerId}, load {servers[0].LoadPercentage}%)");

            // 2. 获取第一个游戏服务器的连接信息。
            Net.GameSession.BindClient(client, servers[0].ServerId);
            await client.RequestGameServerConnectionAsync(servers[0].ServerId);
            if (!await Net.GameSession.WaitForGameServerInfoAsync(10000))
                throw new TimeoutException("No GameServer endpoint from the ConnectServer.");

            // 3. 加密的 GameServer 登录。
            var loginReceived = new TaskCompletionSource<MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            client.LoginResultReceived += result => loginReceived.TrySetResult(result);
            if (!await client.ConnectGameServerAsync(Net.GameSession.GameServerHost, Net.GameSession.GameServerPort))
            {
                GD.PushError("live: game server unreachable");
                return false;
            }
            await client.SendGameServerLoginAsync(username, password);
            var login = await loginReceived.Task.WaitAsync(TimeSpan.FromSeconds(15));
            GD.Print($"live: login result = {login}");
            if (login != MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult.Okay)
            {
                GD.PushError("live: login failed — check credentials/version");
                return false;
            }

            // 4. 获取账号的真实角色列表。
            var rosterReceived = new TaskCompletionSource<Net.RosterEntry[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.CharacterListReceived += roster => rosterReceived.TrySetResult(roster.ToArray());
            await client.RequestCharacterListAsync();
            var roster = await rosterReceived.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if (roster.Length == 0)
            {
                GD.PushError("live: account has no characters — pick another test account");
                return false;
            }
            GD.Print($"live: roster: {string.Join(", ", roster.Select(r => $"{r.Name}({r.Class} Lv{r.Level})"))}");

            // 5. 进入世界；之后由服务端驱动共享状态。
            await client.SendSelectCharacterAsync(roster[0].Name);
            await Net.GameSession.WaitForWorldAsync(TimeSpan.FromSeconds(20));
            var state = Net.GameSession.State;
            var scope = Net.GameSession.Scope;
            GD.Print($"live: IN WORLD — id={state.Id:X4} hp={state.CurrentHealth}/{state.MaximumHealth} mp={state.CurrentMana}/{state.MaximumMana} map={state.MapId} zen={state.InventoryZen}");
            int scopeCount = scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc).Count()
                + scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Count();
            GD.Print($"live: scope objects: {scopeCount}");
            GD.Print("live smoke: PASS");
            return true;
        }

        // -- 服务端测试桩：使用原始 TCP 实现 ConnectServer 协议 --
        public static async Task RunConnectServerStub(CancellationToken ct)
        {
            var listener = new TcpListener(IPAddress.Loopback, 44405);
            listener.Start();
            using var client = await listener.AcceptTcpClientAsync(ct);
            listener.Stop();
            using var stream = client.GetStream();

            // 1. Hello：C1 04 00 01
            await stream.WriteAsync(new byte[] { 0xC1, 0x04, 0x00, 0x01 }, ct);
            await stream.FlushAsync(ct);

            // 2. 等待 ServerListRequest（C1 04 F4 06）。
            var request = new byte[4];
            await ReadExactlyAsync(stream, request, ct);
            if (request[0] != 0xC1 || request[2] != 0xF4)
            {
                GD.PushError($"stub: unexpected request {Convert.ToHexString(request)}");
                return;
            }
            GD.Print($"stub: got request {Convert.ToHexString(request)}");

            // 测试桩不应答 ConnectionInfo 请求（F4 03）——在线冒烟测试会针对真实 ConnectServer 验证该路径。

            // 3. 使用 OpenMU 数据包结构本身构建 ServerListResponse 并回复。
            const int serverCount = 2;
            var response = new byte[ServerListResponse.GetRequiredSize(serverCount)];
            var list = new ServerListResponse(response);
            list.ServerCount = serverCount;
            WriteServerLoad(response, 0, 1, 42);
            WriteServerLoad(response, 1, 2, 87);

            await stream.WriteAsync(response, ct);
            await stream.FlushAsync(ct);
            GD.Print("stub: response sent");

            // 短暂保持套接字存活，让客户端读取循环完成。
            await Task.Delay(300, ct);
        }

        // -- 服务端测试桩：带 OpenMU S6E3 加密栈的 GameServer --
        // 下行使用 PipelinedEncryptor（SimpleModulus 服务端密钥）加密；
        // 上行使用 PipelinedDecryptor（SimpleModulus + Xor32）解密——
        // 与真实 OpenMU GameServer 监听器的组装方式完全一致。
        private static async Task RunGameServerStub(CancellationToken ct)
        {
            var listener = new TcpListener(IPAddress.Loopback, 55901);
            listener.Start();
            using var tcp = await listener.AcceptTcpClientAsync(ct);
            listener.Stop();
            using var stream = tcp.GetStream();

            var decryptor = new PipelinedDecryptor(PipeReader.Create(stream, new StreamPipeReaderOptions(leaveOpen: true)));
            var encryptor = new PipelinedEncryptor(PipeWriter.Create(stream, new StreamPipeWriterOptions(leaveOpen: true)));

            // 1. GameServerEntered（C1 F1 00）：成功标志、ID、版本。
            var entered = new byte[12];
            entered[0] = 0xC1; entered[1] = 12; entered[2] = 0xF1;
            entered[4] = 0x01;
            entered[5] = 0x11; entered[6] = 0x22;
            Encoding.ASCII.GetBytes("2.04d").CopyTo(entered, 7);
            await WritePacketAsync(encryptor, entered, ct);

            // 2. Login（C3 F1 01）——通过管线解密后到达。
            var login = await ReadPacketAsync(decryptor.Reader, ct);
            if (login[2] != 0xF1 || login[3] != 0x01)
            {
                GD.PushError($"gs stub: expected login, got {Convert.ToHexString(login)}");
                return;
            }
            var user = DecryptXor3(login.AsSpan(4, 10));
            GD.Print($"gs stub: login for '{user}' accepted");

            // 3. LoginResponse：成功（C1 F1 01 01）。
            await WritePacketAsync(encryptor, new byte[] { 0xC1, 0x05, 0xF1, 0x01, 0x01 }, ct);

            // 4. 角色列表请求（C3 F3 00）。
            var listRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (listRequest[2] != 0xF3 || listRequest[3] != 0x00)
            {
                GD.PushError($"gs stub: expected list request, got {Convert.ToHexString(listRequest)}");
                return;
            }

            // 5. CharacterList（C1 F3 00）：两个 34 字节条目。外观头字节遵循 OpenMU 序列化器：
            //    (classNumber << 3) | pose。
            const int entrySize = 34;
            var response = new byte[8 + 2 * entrySize];
            response[0] = 0xC1; response[1] = (byte)response.Length;
            response[2] = 0xF3; response[3] = 0x00;
            response[6] = 2;
            WriteCharacter(response, 8, 0, "StubKnight", 42, 4);  // 暗黑骑士
            WriteCharacter(response, 8 + entrySize, 1, "StubElf", 7, 8); // 精灵
            await WritePacketAsync(encryptor, response, ct);
            GD.Print("gs stub: character list sent");

            // 6. 选择角色 → CharacterInformation。
            var select = await ReadPacketAsync(decryptor.Reader, ct);
            GD.Print($"gs stub: select packet {Convert.ToHexString(select[..Math.Min(16, select.Length)])}");

            var info = new byte[72];                   // CharacterInformation（C3 F3 03）
            info[0] = 0xC3; info[1] = 72; info[2] = 0xF3; info[3] = 0x03;
            info[6] = 2; // Devias 地图，有效出生点 (0, 0)
            BinaryPrimitives.WriteUInt64BigEndian(info.AsSpan(8, 8), 12_345_678);
            BinaryPrimitives.WriteUInt64BigEndian(info.AsSpan(16, 8), 20_000_000);
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(34, 2), 888);  // 当前生命值
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(36, 2), 999);  // 最大生命值
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(38, 2), 333);  // 当前魔法值
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(40, 2), 444);  // 最大魔法值
            await WritePacketAsync(encryptor, info, ct);
            GD.Print("gs stub: entered + character info sent");

            // 7. 视野填充：一个玩家 + 一个 NPC 进入视野。玩家通过外观数据穿着 Class02..06 套装
            //    （职业 1 = 暗黑骑士，头盔 2，护甲 3，护腿 4，手套 5，靴子 6，空手），
            //    与主角的 Class01 外观区分开。
            var scopeChars = new byte[5 + 1 * 36];
            scopeChars[0] = 0xC2; scopeChars[1] = 0; scopeChars[2] = (byte)scopeChars.Length;
            scopeChars[3] = 0x12; scopeChars[4] = 1;
            scopeChars[5] = 0x80; scopeChars[6] = 0x01;             // ID 0x8001（大端）
            scopeChars[7] = 136; scopeChars[8] = 132;                // x, y
            var appearance = new byte[18];
            appearance[0] = 1 << 3;                                  // 职业 1（暗黑骑士），姿态 0
            appearance[3] = (2 << 4) | 3;                            // 头盔 2（高半字节），护甲 3（低半字节）
            appearance[4] = (4 << 4) | 5;                            // 护腿 4，手套 5
            appearance[5] = 6 << 4;                                  // 靴子 6
            appearance[1] = 0xFF; appearance[2] = 0xFF;              // 空手
            appearance[12] = 0xF0; appearance[13] = 0xF0;            // 手部分组：无
            appearance.CopyTo(scopeChars, 5 + 4);
            scopeChars[5 + 22] = (byte)'W'; scopeChars[5 + 23] = (byte)'i'; // 名称 "Wiz"
            scopeChars[5 + 24] = (byte)'z';
            scopeChars[5 + 32] = 136; scopeChars[5 + 33] = 132;      // 目标 x/y
            await WritePacketAsync(encryptor, scopeChars, ct);

            var scopeNpcs = new byte[5 + 1 * 10];
            scopeNpcs[0] = 0xC2; scopeNpcs[1] = 0; scopeNpcs[2] = (byte)scopeNpcs.Length;
            scopeNpcs[3] = 0x13; scopeNpcs[4] = 1;
            scopeNpcs[5] = 0x80; scopeNpcs[6] = 0x02;                // ID 0x8002（大端）
            scopeNpcs[7] = 0; scopeNpcs[8] = 8;                      // 类型 8（大端）
            scopeNpcs[9] = 122; scopeNpcs[10] = 124;                 // x, y
            scopeNpcs[11] = 122; scopeNpcs[12] = 124;                // 目标 x/y
            scopeNpcs[13] = 0;                                       // 朝向
            await WritePacketAsync(encryptor, scopeNpcs, ct);
            GD.Print("gs stub: scope packets sent");

            // 8. 视野玩家向东行走两个地块（C1 0xD4 ObjectWalked）。
            await Task.Delay(400, ct);
            var walked = new byte[8];
            walked[0] = 0xC1; walked[1] = 8; walked[2] = 0xD4;
            walked[3] = 0x80; walked[4] = 0x01;                      // ID 0x8001（大端）
            walked[5] = 138; walked[6] = 132;                        // 目标 x/y
            walked[7] = 0x02;                                        // 朝向（东）
            await WritePacketAsync(encryptor, walked, ct);
            GD.Print("gs stub: object-walked packet sent");

            // 9. 聊天行（C1 0D ServerMessage）：金色公告 + 普通聊天。
            await Task.Delay(300, ct);
            await WritePacketAsync(encryptor, BuildChatPacket(0, "Welcome to the MU Godot rebuild!"), ct);
            await Task.Delay(150, ct);
            await WritePacketAsync(encryptor, BuildChatPacket(1, "Wiz: hello from the encrypted stub"), ct);
            GD.Print("gs stub: chat packets sent");

            // 10. 背包列表（C3 F3 10）：两件道具——槽位 12 的剑（分组 0，#1）与槽位 20 的药水（分组 14）。
            var inventory = new byte[5 + 2 * 13];
            inventory[0] = 0xC3; inventory[1] = (byte)inventory.Length;
            inventory[2] = 0xF3; inventory[3] = 0x10; inventory[4] = 2;
            inventory[5] = 12; inventory[5 + 1] = 1; inventory[5 + 6] = 0 << 4;  // 剑 分组 0
            inventory[5 + 13] = 20; inventory[5 + 14] = 0; inventory[5 + 19] = 14 << 4; // 药水 分组 14
            await WritePacketAsync(encryptor, inventory, ct);
            GD.Print("gs stub: inventory packet sent");

            // 11. 物品移动：客户端发送 C3 0x24 ItemMoveRequest（请求与确认共用操作码，
            //     通过方向区分）；测试桩回显 ItemMoved。
            var moveRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (moveRequest[2] != 0x24)
            {
                GD.PushError($"gs stub: expected item-move request, got {Convert.ToHexString(moveRequest[..Math.Min(8, moveRequest.Length)])}");
                return;
            }
            // 布局：[3] 来源存储，[4] 来源槽位，[5..16] 道具数据，[17] 目标存储，[18] 目标槽位。
            byte fromSlot = moveRequest[4];
            byte toSlot = moveRequest[18];
            GD.Print($"gs stub: item move {fromSlot} -> {toSlot}");

            var moved = new byte[5 + 12];
            moved[0] = 0xC3; moved[1] = (byte)moved.Length; moved[2] = 0x24;
            moved[3] = 0;    // ItemStorageKind.Inventory（背包）
            moved[4] = toSlot;
            moveRequest[5..17].CopyTo(moved, 5); // 回显道具数据
            await WritePacketAsync(encryptor, moved, ct);
            GD.Print("gs stub: item-moved confirmation sent");

            // 12. 技能列表（C1 F3 11）：两个骑士技能。大端序打包值：
            //     (number << 8) | (number & 7) | level << 3。
            var skills = new byte[6 + 2 * 4];
            skills[0] = 0xC1; skills[1] = (byte)skills.Length;
            skills[2] = 0xF3; skills[3] = 0x11; skills[4] = 2; skills[5] = 0;
            skills[6] = 0;   // 快捷栏槽位 0
            skills[7] = 1;   // 落斩（#1）
            skills[8] = (1 & 7) | (0 << 3);
            skills[6 + 4] = 1; // 快捷栏槽位 1
            skills[7 + 4] = 6; // 螺旋斩（#6）
            skills[8 + 4] = (6 & 7) | (2 << 3); // 等级 2
            await WritePacketAsync(encryptor, skills, ct);
            GD.Print("gs stub: skill list sent");

            // 13. 商店列表（C2 0x31）：窗口类型 0，两件商品。
            var store = new byte[6 + 2 * 13];
            store[0] = 0xC2; store[1] = 0; store[2] = (byte)store.Length;
            store[3] = 0x31; store[4] = 0; store[5] = 2;
            store[6] = 0; store[7] = 2; store[6 + 6] = 0 << 4;        // 剑 #2，分组 0
            store[6 + 13] = 1; store[7 + 13] = 3; store[6 + 19] = 7 << 4; // 头盔 #3，分组 7
            await WritePacketAsync(encryptor, store, ct);
            GD.Print("gs stub: store list sent");

            // 14. 购买：客户端请求商店槽位 0；测试桩将道具放入背包槽位 30 并扣除 500 Zen。
            var buyRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (buyRequest[2] != 0x32)
            {
                GD.PushError($"gs stub: expected buy request, got {Convert.ToHexString(buyRequest[..Math.Min(8, buyRequest.Length)])}");
                return;
            }
            GD.Print($"gs stub: buy requested (shop slot {buyRequest[3]})");

            var bought = new byte[4 + 12];
            bought[0] = 0xC3; bought[1] = (byte)bought.Length; bought[2] = 0x32;
            bought[3] = 30;                 // 背包槽位
            bought[4] = 2;                  // 剑 #2
            bought[4 + 5] = 0 << 4;         // 分组 0
            await WritePacketAsync(encryptor, bought, ct);

            var money = new byte[8];
            money[0] = 0xC1; money[1] = 8; money[2] = 0x22; money[3] = 0xFE;
            money[4] = 0; money[5] = 0; money[6] = 0x0B; money[7] = 0xB8; // 3000 Zen（大端）
            await WritePacketAsync(encryptor, money, ct);
            GD.Print("gs stub: item bought + zen update sent");

            await WritePacketAsync(encryptor, [0xC1, 0x06, 0x14, 0x01, 0x80, 0x02], ct);
            await Task.Delay(500, ct);
        }

        private static byte[] BuildChatPacket(byte type, string text)
        {
            var body = Encoding.UTF8.GetBytes(text);
            var packet = new byte[5 + body.Length + 1];
            packet[0] = 0xC1; packet[1] = (byte)packet.Length; packet[2] = 0x0D;
            packet[3] = type;
            body.CopyTo(packet, 4);
            packet[4 + body.Length] = 0; // null terminator
            return packet;
        }

        private static void WriteCharacter(byte[] target, int offset, byte slot, string name, ushort level, byte classNumber)
        {
            target[offset] = slot;
            Encoding.ASCII.GetBytes(name, target.AsSpan(offset + 1, 10));
            BinaryPrimitives.WriteUInt16LittleEndian(target.AsSpan(offset + 12, 2), level);
            target[offset + 14] = 0; // 状态
            target[offset + 15] = (byte)(classNumber << 3); // 外观头：class<<3 | pose(0)
            target[offset + 16] = 0xDC; // 类似皮肤/姿态的字节，解析器会忽略
        }

        private static string DecryptXor3(ReadOnlySpan<byte> data)
        {
            var keys = DefaultKeys.Xor3Keys;
            var chars = new char[data.Length];
            for (int i = 0; i < data.Length; i++)
                chars[i] = data[i] == 0 ? '\0' : (char)(data[i] ^ keys[i % 3]);
            return new string(chars).TrimEnd('\0');
        }

        private static async Task WritePacketAsync(IPipelinedEncryptor encryptor, byte[] packet, CancellationToken ct)
        {
            await encryptor.Writer.WriteAsync(packet, ct);
            await encryptor.Writer.FlushAsync(ct);
        }

        private static async Task<byte[]> ReadPacketAsync(PipeReader reader, CancellationToken ct)
        {
            while (true)
            {
                var result = await reader.ReadAsync(ct);
                var buffer = result.Buffer;
                if (TryParsePacket(ref buffer, out var packet))
                {
                    reader.AdvanceTo(buffer.Start);
                    return packet;
                }
                reader.AdvanceTo(buffer.Start, buffer.End);
                if (result.IsCompleted)
                    throw new System.IO.IOException("gs stub: connection closed before a full packet arrived");
            }
        }

        private static bool TryParsePacket(ref ReadOnlySequence<byte> buffer, out byte[] packet)
        {
            packet = Array.Empty<byte>();
            if (buffer.Length < 3)
                return false;
            var span = buffer.FirstSpan;
            int length = span[0] switch
            {
                0xC1 or 0xC3 => span[1],
                0xC2 or 0xC4 => (span[1] << 8) | span[2],
                _ => 0,
            };
            if (length < 3 || buffer.Length < length)
                return false;
            packet = buffer.Slice(0, length).ToArray();
            buffer = buffer.Slice(length);
            return true;
        }

        private static async Task ReadExactlyAsync(NetworkStream stream, byte[] buffer, CancellationToken ct)
        {
            int read = 0;
            while (read < buffer.Length)
            {
                var n = await stream.ReadAsync(buffer.AsMemory(read), ct);
                if (n == 0) throw new System.IO.IOException("connection closed");
                read += n;
            }
        }

        // ServerLoadInfo 条目（4 字节）位于偏移 7 + index * 4：
        // 小端 ushort ServerId、byte LoadPercentage、1 字节填充。
        private static void WriteServerLoad(byte[] response, int index, ushort id, byte load)
        {
            int offset = 7 + index * 4;
            response[offset] = (byte)id;
            response[offset + 1] = (byte)(id >> 8);
            response[offset + 2] = load;
        }
    }
}
