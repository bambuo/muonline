// GodotClient/src/NetSmoke.cs
// Spike: proves the S6 protocol stack (MUnique.OpenMU.Network + Pipelines) works
// inside the Godot runtime. Two local stubs speak the wire protocol:
//   ConnectServer: Hello -> ServerListRequest -> ServerListResponse.
//   GameServer (encrypted): Hello -> LoginLongPassword (XOR3 credentials over
//   the SimpleModulus+Xor32 pipeline) -> LoginResponse -> CharacterListRequest
//   -> CharacterList with two roster entries. The client parses everything
//   with the same components the real flow uses (MuNetworkClient/MuConnectionManager).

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
            // Live-connection mode: exercise the full stack against a real
            // OpenMU server (MU_SPIKE_LIVE=1) instead of the local stubs.
            if (OS.GetEnvironment("MU_SPIKE_LIVE") == "1")
            {
                await RunLiveTestAsync();
                if (Engine.GetMainLoop() is SceneTree liveTree)
                    liveTree.Quit();
                return;
            }

            var stub = RunConnectServerStub(CancellationToken.None);

            // Client side now exercises the real ported components:
            // MuNetworkClient -> MuConnectionManager + MuPacketRouter.
            await using var client = new Net.MuNetworkClient();
            var received = new TaskCompletionSource<string[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            var serverLines = new System.Collections.Generic.List<string>();
            client.Log += msg =>
            {
                GD.Print($"net: {msg}");
                if (msg.StartsWith("server "))
                {
                    // First parsed server-list entry completes the wait (further
                    // TrySetResult calls are no-ops).
                    serverLines.Add(msg);
                    received.TrySetResult(serverLines.ToArray());
                }
            };

            var ok = await client.ConnectConnectServerAsync("127.0.0.1", 44405);
            if (!ok)
            {
                GD.PushError("net smoke: connect failed");
                return;
            }

            var servers = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (servers.Length == 0)
            {
                GD.PushError("net smoke: no server list received");
                return;
            }

            await stub;

            // Shared-core usage proof: state layer from Client.Core inside Godot.
            // CharacterState requires an ILoggerFactory; use whatever the host
            // injected into CoreRuntime (Main._Ready) or fall back to a null logger.
            var loggerFactory = Client.Main.CoreRuntime.AppLoggerFactory ?? NullLoggerFactory.Instance;
            var state = new Client.Main.Core.Client.CharacterState(loggerFactory);
            var scope = new Client.Main.Core.Client.ScopeManager(loggerFactory, state);
            scope.AddOrUpdatePlayerInScope(0x1101, 0x1101, 128, 60, "SmokeTester");
            int players = scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Count();
            GD.Print($"core: CharacterState loaded (hp={state.CurrentHealth}/{state.MaximumHealth}, scope players={players})");
            GD.Print("net smoke: connect-server PASS");

            // ── GameServer login smoke: encrypted pipeline end-to-end ──
            bool gsOk = await RunGameServerLoginSmokeAsync();
            if (!gsOk)
            {
                if (Engine.GetMainLoop() is SceneTree failTree)
                    failTree.Quit();
                return;
            }

            // ── Audio smoke: a synthesized sine WAV decodes and plays through
            //     the pipeline; a missing file degrades to a log line.
            MuAudio.PlayBgm("/tmp/mu_migrate/definitely-missing.mp3");
            string tonePath = "/tmp/mu_migrate/audio_smoke.wav";
            WriteSineWav(tonePath, 440, 0.1);
            MuAudio.PlaySfx(tonePath);
            await Task.Delay(300);
            GD.Print("audio smoke: sine played, missing bgm skipped");

            GD.Print("net smoke: PASS");

            // Unattended runs (CI / shell smoke) should not keep the engine
            // alive — quit on success and failure alike.
            if (Engine.GetMainLoop() is SceneTree tree)
                tree.Quit();
        }

        // Synthesizes a 16-bit mono PCM sine WAV for the audio smoke.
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
            data[22] = 1;  // mono
            data[24] = (byte)(rate & 0xFF); data[25] = (byte)((rate >> 8) & 0xFF); data[26] = (byte)((rate >> 16) & 0xFF); data[27] = (byte)((rate >> 24) & 0xFF);
            int byteRate = rate * 2;
            data[28] = (byte)(byteRate & 0xFF); data[29] = (byte)((byteRate >> 8) & 0xFF); data[30] = (byte)((byteRate >> 16) & 0xFF); data[31] = (byte)((byteRate >> 24) & 0xFF);
            data[32] = 2;  // block align
            data[34] = 16; // bits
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

        private static async Task<bool> RunGameServerLoginSmokeAsync()
        {
            var stub = RunGameServerStub(CancellationToken.None);

            await using var client = new Net.MuNetworkClient();
            var loginReceived = new TaskCompletionSource<MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var rosterReceived = new TaskCompletionSource<Net.RosterEntry[]>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            client.LoginResultReceived += result => loginReceived.TrySetResult(result);
            client.CharacterListReceived += roster => rosterReceived.TrySetResult(roster.ToArray());

            // In-world handlers drive a real CharacterState + ScopeManager,
            // exactly like the game scene does after entering the world.
            var loggerFactory = Client.Main.CoreRuntime.AppLoggerFactory ?? NullLoggerFactory.Instance;
            var worldState = new Client.Main.Core.Client.CharacterState(loggerFactory);
            var worldScope = new Client.Main.Core.Client.ScopeManager(loggerFactory, worldState);
            Net.GameSession.AttachInGameHandlers(client, worldState, worldScope);

            if (!await client.ConnectGameServerAsync("127.0.0.1", 55901))
            {
                GD.PushError("gs smoke: game-server connect failed");
                return false;
            }

            await client.SendGameServerLoginAsync("smoketest", "smokepass"); // MU accounts are ≤10 chars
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

            // Enter the world: the stub answers with GameServerEntered +
            // CharacterInformation; the handlers must land both in the state
            // (the deferred marshalling runs while we poll).
            await client.SendSelectCharacterAsync("StubKnight");
            var deadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < deadline
                   && (worldState.Id != 0x1122 || worldState.CurrentHealth != 888))
            {
                await Task.Delay(100);
            }
            if (worldState.Id != 0x1122 || worldState.CurrentHealth != 888
                || worldState.MaximumHealth != 999 || worldState.CurrentMana != 333 || worldState.MaximumMana != 444
                || worldState.Experience != 12_345_678 || worldState.ExperienceForNextLevel != 20_000_000
                || worldState.MapId != 0)
            {
                GD.PushError($"gs smoke: in-world state mismatch: id={worldState.Id:X4} hp={worldState.CurrentHealth}/{worldState.MaximumHealth} mp={worldState.CurrentMana}/{worldState.MaximumMana} exp={worldState.Experience}/{worldState.ExperienceForNextLevel} map={worldState.MapId}");
                return false;
            }
            GD.Print($"gs: in-world state driven by server: id={worldState.Id:X4} hp={worldState.CurrentHealth}/{worldState.MaximumHealth} mp={worldState.CurrentMana}/{worldState.MaximumMana} exp={worldState.Experience}");

            // Scope population must land in the shared ScopeManager too.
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

            // The scope player must end up at the walked target tile. The scope
            // keys are masked ids (0x8001 & 0x7FFF == 0x0001).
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

            // Chat lines must arrive decoded through the static event.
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

            // Inventory items must land in the shared CharacterState.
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

            // Subscribe for the skill list and the store list BEFORE
            // triggering the item move: the stub sends confirmation, skills
            // and wares in one burst, before this coroutine resumes.
            Net.GameSession.SkillListEntry[]? decodedSkills = null;
            Net.GameSession.SkillListReceived += list => decodedSkills = list.ToArray();
            Net.GameSession.StoreItem[]? storeWares = null;
            Net.GameSession.StoreListReceived += wares => storeWares = wares.ToArray();

            // Item-move round trip: drag the sword 12 -> 13 (as the UI does),
            // the stub confirms with 0x24 and the state must follow.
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

            // Skill list must arrive decoded (subscription happened above,
            // before the move burst).
            var skillDeadline = System.Environment.TickCount64 + 3000;
            while (System.Environment.TickCount64 < skillDeadline && decodedSkills == null)
                await Task.Delay(100);
            if (decodedSkills == null || decodedSkills.Length != 2
                || decodedSkills[0].SkillNumber != 1 || decodedSkills[0].Level != 0
                || decodedSkills[1].SkillNumber != 6 || decodedSkills[1].Level != 2
                || decodedSkills[1].QuickSlotIndex != 1)
            {
                GD.PushError($"gs smoke: skill list mismatch: count={decodedSkills?.Length.ToString() ?? "null"}"
                    + (decodedSkills == null ? "" : $" data={string.Join(",", System.Linq.Enumerable.Select(decodedSkills, s => $"{s.QuickSlotIndex}/{s.SkillNumber}/L{s.Level}"))}"));
                return false;
            }
            GD.Print($"gs: skills decoded: #{decodedSkills[0].SkillNumber} Lv{decodedSkills[0].Level}, #{decodedSkills[1].SkillNumber} Lv{decodedSkills[1].Level}");

            // Store list (subscribed above, before the burst); buying shop
            // slot 0 must put the sword into inventory slot 30 and update Zen.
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
            return true;
        }


        /// <summary>
        /// Full live round trip against a real OpenMU: ConnectServer list →
        /// connection info → encrypted GameServer login (test0/test0) →
        /// real character list → enter the world → server-driven state/scope.
        /// </summary>
        private static async Task RunLiveTestAsync()
        {
            var loggerFactory = Client.Main.CoreRuntime.AppLoggerFactory ?? NullLoggerFactory.Instance;
            var state = new Client.Main.Core.Client.CharacterState(loggerFactory);
            var scope = new Client.Main.Core.Client.ScopeManager(loggerFactory, state);
            await using var client = new Net.MuNetworkClient();
            Net.GameSession.AttachInGameHandlers(client, state, scope);

            client.Log += msg => GD.Print($"net: {msg}");

            // 1. ConnectServer: list of game servers.
            var listReceived = new TaskCompletionSource<Net.ServerEntry[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.ServerListReceived += entries => listReceived.TrySetResult(entries.ToArray());
            if (!await client.ConnectConnectServerAsync("127.0.0.1", 44405))
            {
                GD.PushError("live: connect-server unreachable");
                return;
            }
            var servers = await listReceived.Task.WaitAsync(TimeSpan.FromSeconds(10));
            GD.Print($"live: {servers.Length} game servers listed (first: {servers[0].ServerId}, load {servers[0].LoadPercentage}%)");

            // 2. Connection info for the first game server.
            var infoReceived = new TaskCompletionSource<Net.GameServerConnectionInfo>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.ConnectionInfoReceived += info => infoReceived.TrySetResult(info);
            await client.RequestGameServerConnectionAsync(servers[0].ServerId);
            var endpoint = await infoReceived.Task.WaitAsync(TimeSpan.FromSeconds(10));
            GD.Print($"live: game server at {endpoint.Host}:{endpoint.Port}");

            // 3. Encrypted GameServer login with the seeded test account.
            var loginReceived = new TaskCompletionSource<MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            client.LoginResultReceived += result => loginReceived.TrySetResult(result);
            if (!await client.ConnectGameServerAsync(endpoint.Host, endpoint.Port))
            {
                GD.PushError("live: game server unreachable");
                return;
            }
            await client.SendGameServerLoginAsync("test0", "test0");
            var login = await loginReceived.Task.WaitAsync(TimeSpan.FromSeconds(15));
            GD.Print($"live: login result = {login}");
            if (login != MUnique.OpenMU.Network.Packets.ServerToClient.LoginResponse.LoginResult.Okay)
            {
                GD.PushError("live: login failed — check credentials/version");
                return;
            }

            // 4. The account's real character list.
            var rosterReceived = new TaskCompletionSource<Net.RosterEntry[]>(TaskCreationOptions.RunContinuationsAsynchronously);
            client.CharacterListReceived += roster => rosterReceived.TrySetResult(roster.ToArray());
            await client.RequestCharacterListAsync();
            var roster = await rosterReceived.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if (roster.Length == 0)
            {
                GD.PushError("live: account has no characters — pick another test account");
                return;
            }
            GD.Print($"live: roster: {string.Join(", ", roster.Select(r => $"{r.Name}({r.Class} Lv{r.Level})"))}");

            // 5. Enter the world; the server then drives the shared state.
            await client.SendSelectCharacterAsync(roster[0].Name);
            var worldDeadline = System.Environment.TickCount64 + 20_000;
            while (System.Environment.TickCount64 < worldDeadline
                   && (state.Id == 0xFFFF || state.MaximumHealth <= 1))
            {
                await Task.Delay(200);
            }
            if (state.Id == 0xFFFF || state.MaximumHealth <= 1)
            {
                GD.PushError($"live: no character data after select (id={state.Id:X4}, hp={state.CurrentHealth}/{state.MaximumHealth})");
                return;
            }
            GD.Print($"live: IN WORLD — id={state.Id:X4} hp={state.CurrentHealth}/{state.MaximumHealth} mp={state.CurrentMana}/{state.MaximumMana} map={state.MapId} zen={state.InventoryZen}");
            int scopeCount = scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Npc).Count()
                + scope.GetScopeItems(Client.Main.Core.Models.ScopeObjectType.Player).Count();
            GD.Print($"live: scope objects: {scopeCount}");
            GD.Print("live smoke: PASS");
        }

        // -- server side stub: raw TCP speaking the ConnectServer protocol --
        public static async Task RunConnectServerStub(CancellationToken ct)
        {
            var listener = new TcpListener(IPAddress.Loopback, 44405);
            listener.Start();
            using var client = await listener.AcceptTcpClientAsync(ct);
            listener.Stop();
            using var stream = client.GetStream();

            // 1. Hello: C1 04 00 01
            await stream.WriteAsync(new byte[] { 0xC1, 0x04, 0x00, 0x01 }, ct);
            await stream.FlushAsync(ct);

            // 2. Wait for the ServerListRequest (C1 04 F4 06).
            var request = new byte[4];
            await ReadExactlyAsync(stream, request, ct);
            if (request[0] != 0xC1 || request[2] != 0xF4)
            {
                GD.PushError($"stub: unexpected request {Convert.ToHexString(request)}");
                return;
            }
            GD.Print($"stub: got request {Convert.ToHexString(request)}");

            // The stub never answers ConnectionInfo requests (F4 03) — the
            // live smoke exercises that path against the real ConnectServer.

            // 3. Respond with a ServerListResponse built by the OpenMU packet struct itself.
            const int serverCount = 2;
            var response = new byte[ServerListResponse.GetRequiredSize(serverCount)];
            var list = new ServerListResponse(response);
            list.ServerCount = serverCount;
            WriteServerLoad(response, 0, 1, 42);
            WriteServerLoad(response, 1, 2, 87);

            await stream.WriteAsync(response, ct);
            await stream.FlushAsync(ct);
            GD.Print("stub: response sent");

            // Keep the socket alive briefly so the client's read loop finishes.
            await Task.Delay(300, ct);
        }

        // -- server side stub: GameServer with the OpenMU S6E3 encryption stack --
        // Downlink is encrypted with PipelinedEncryptor (SimpleModulus server key);
        // uplink is decrypted with PipelinedDecryptor (SimpleModulus + Xor32) —
        // exactly what a real OpenMU GameServer listener assembles.
        private static async Task RunGameServerStub(CancellationToken ct)
        {
            var listener = new TcpListener(IPAddress.Loopback, 55901);
            listener.Start();
            using var tcp = await listener.AcceptTcpClientAsync(ct);
            listener.Stop();
            using var stream = tcp.GetStream();

            var decryptor = new PipelinedDecryptor(PipeReader.Create(stream, new StreamPipeReaderOptions(leaveOpen: true)));
            var encryptor = new PipelinedEncryptor(PipeWriter.Create(stream, new StreamPipeWriterOptions(leaveOpen: true)));

            // 1. Hello (C1 00): version + serial, sent in the clear.
            var hello = new byte[12];
            hello[0] = 0xC1; hello[1] = 12; hello[2] = 0x00;
            Encoding.ASCII.GetBytes("2.04d").CopyTo(hello, 3);
            await WritePacketAsync(encryptor, hello, ct);

            // 2. Login (C3 F1 01) — arrives decrypted through the pipeline.
            var login = await ReadPacketAsync(decryptor.Reader, ct);
            if (login[2] != 0xF1 || login[3] != 0x01)
            {
                GD.PushError($"gs stub: expected login, got {Convert.ToHexString(login)}");
                return;
            }
            var user = DecryptXor3(login.AsSpan(4, 10));
            GD.Print($"gs stub: login for '{user}' accepted");

            // 3. LoginResponse: Okay (C1 F1 01 01).
            await WritePacketAsync(encryptor, new byte[] { 0xC1, 0x05, 0xF1, 0x01, 0x01 }, ct);

            // 4. Character list request (C3 F3 00).
            var listRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (listRequest[2] != 0xF3 || listRequest[3] != 0x00)
            {
                GD.PushError($"gs stub: expected list request, got {Convert.ToHexString(listRequest)}");
                return;
            }

            // 5. CharacterList (C1 F3 00): two 34-byte entries. The appearance
            //    head byte follows the OpenMU serializer: (classNumber << 3) | pose.
            const int entrySize = 34;
            var response = new byte[8 + 2 * entrySize];
            response[0] = 0xC1; response[1] = (byte)response.Length;
            response[2] = 0xF3; response[3] = 0x00;
            response[6] = 2;
            WriteCharacter(response, 8, 0, "StubKnight", 42, 1);  // DarkKnight
            WriteCharacter(response, 8 + entrySize, 1, "StubElf", 7, 2); // FairyElf
            await WritePacketAsync(encryptor, response, ct);
            GD.Print("gs stub: character list sent");

            // 6. Select (C1 F3 03) → GameServerEntered + CharacterInformation,
            //    exactly what an OpenMU server sends when the world is entered.
            var select = await ReadPacketAsync(decryptor.Reader, ct);
            GD.Print($"gs stub: select packet {Convert.ToHexString(select[..Math.Min(16, select.Length)])}");

            var entered = new byte[12];
            entered[0] = 0xC1; entered[1] = 12; entered[2] = 0xF1; entered[3] = 0x00;
            entered[4] = 0x01;                        // success
            entered[5] = 0x11; entered[6] = 0x22;     // player id 0x1122 (BE)
            Encoding.ASCII.GetBytes("2.04d").CopyTo(entered, 7);
            await WritePacketAsync(encryptor, entered, ct);

            var info = new byte[72];                   // CharacterInformation (C3 F3 03)
            info[0] = 0xC3; info[1] = 72; info[2] = 0xF3; info[3] = 0x03;
            info[4] = 100; info[5] = 120; info[6] = 0; info[7] = 0; // x, y, map, direction
            BinaryPrimitives.WriteUInt64BigEndian(info.AsSpan(8, 8), 12_345_678);
            BinaryPrimitives.WriteUInt64BigEndian(info.AsSpan(16, 8), 20_000_000);
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(34, 2), 888);  // hp
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(36, 2), 999);  // max hp
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(38, 2), 333);  // mp
            BinaryPrimitives.WriteUInt16LittleEndian(info.AsSpan(40, 2), 444);  // max mp
            await WritePacketAsync(encryptor, info, ct);
            GD.Print("gs stub: entered + character info sent");

            // 7. Scope population: one player + one NPC enter the view. The
            //    player wears the Class02..06 set via the appearance blob
            //    (class 1 = DarkKnight, helm 2, armor 3, pants 4, gloves 5,
            //    boots 6, empty hands) — distinct from the hero's Class01 look.
            var scopeChars = new byte[5 + 1 * 36];
            scopeChars[0] = 0xC2; scopeChars[1] = 0; scopeChars[2] = (byte)scopeChars.Length;
            scopeChars[3] = 0x12; scopeChars[4] = 1;
            scopeChars[5] = 0x80; scopeChars[6] = 0x01;             // id 0x8001 (BE)
            scopeChars[7] = 136; scopeChars[8] = 132;                // x, y
            var appearance = new byte[18];
            appearance[0] = 1 << 3;                                  // class 1 (DK), pose 0
            appearance[3] = (2 << 4) | 3;                            // helm 2 (high nibble), armor 3 (low)
            appearance[4] = (4 << 4) | 5;                            // pants 4, gloves 5
            appearance[5] = 6 << 4;                                  // boots 6
            appearance[1] = 0xFF; appearance[2] = 0xFF;              // empty hands
            appearance[12] = 0xF0; appearance[13] = 0xF0;            // hand groups: none
            appearance.CopyTo(scopeChars, 5 + 4);
            scopeChars[5 + 22] = (byte)'W'; scopeChars[5 + 23] = (byte)'i'; // "Wiz" name
            scopeChars[5 + 24] = (byte)'z';
            scopeChars[5 + 32] = 136; scopeChars[5 + 33] = 132;      // target x/y
            await WritePacketAsync(encryptor, scopeChars, ct);

            var scopeNpcs = new byte[5 + 1 * 10];
            scopeNpcs[0] = 0xC2; scopeNpcs[1] = 0; scopeNpcs[2] = (byte)scopeNpcs.Length;
            scopeNpcs[3] = 0x13; scopeNpcs[4] = 1;
            scopeNpcs[5] = 0x80; scopeNpcs[6] = 0x02;                // id 0x8002 (BE)
            scopeNpcs[7] = 0; scopeNpcs[8] = 8;                      // type 8 (BE)
            scopeNpcs[9] = 122; scopeNpcs[10] = 124;                 // x, y
            scopeNpcs[11] = 122; scopeNpcs[12] = 124;                // target x/y
            scopeNpcs[13] = 0;                                       // rotation
            await WritePacketAsync(encryptor, scopeNpcs, ct);
            GD.Print("gs stub: scope packets sent");

            // 8. The scope player walks two tiles east (C1 0xD4 ObjectWalked).
            await Task.Delay(400, ct);
            var walked = new byte[8];
            walked[0] = 0xC1; walked[1] = 8; walked[2] = 0xD4;
            walked[3] = 0x80; walked[4] = 0x01;                      // id 0x8001 (BE)
            walked[5] = 138; walked[6] = 132;                        // target x/y
            walked[7] = 0x02;                                        // rotation (east)
            await WritePacketAsync(encryptor, walked, ct);
            GD.Print("gs stub: object-walked packet sent");

            // 9. Chat lines (C1 0D ServerMessage): golden notice + normal chat.
            await Task.Delay(300, ct);
            await WritePacketAsync(encryptor, BuildChatPacket(0, "Welcome to the MU Godot rebuild!"), ct);
            await Task.Delay(150, ct);
            await WritePacketAsync(encryptor, BuildChatPacket(1, "Wiz: hello from the encrypted stub"), ct);
            GD.Print("gs stub: chat packets sent");

            // 10. Inventory list (C3 F3 10): two items — a sword in slot 12
            //     (group 0, #1) and a potion in slot 20 (group 14).
            var inventory = new byte[5 + 2 * 13];
            inventory[0] = 0xC3; inventory[1] = (byte)inventory.Length;
            inventory[2] = 0xF3; inventory[3] = 0x10; inventory[4] = 2;
            inventory[5] = 12; inventory[5 + 1] = 1; inventory[5 + 6] = 0 << 4;  // sword group 0
            inventory[5 + 13] = 20; inventory[5 + 14] = 0; inventory[5 + 19] = 14 << 4; // potion group 14
            await WritePacketAsync(encryptor, inventory, ct);
            GD.Print("gs stub: inventory packet sent");

            // 11. Item move: the client sends C3 0x24 ItemMoveRequest (the
            //     request and the confirmation share the code, direction
            //     tells them apart); the stub echoes back ItemMoved.
            var moveRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (moveRequest[2] != 0x24)
            {
                GD.PushError($"gs stub: expected item-move request, got {Convert.ToHexString(moveRequest[..Math.Min(8, moveRequest.Length)])}");
                return;
            }
            // Layout: [3] fromStorage, [4] fromSlot, [5..16] itemData,
            // [17] toStorage, [18] toSlot.
            byte fromSlot = moveRequest[4];
            byte toSlot = moveRequest[18];
            GD.Print($"gs stub: item move {fromSlot} -> {toSlot}");

            var moved = new byte[5 + 12];
            moved[0] = 0xC3; moved[1] = (byte)moved.Length; moved[2] = 0x24;
            moved[3] = 0;    // ItemStorageKind.Inventory
            moved[4] = toSlot;
            moveRequest[5..17].CopyTo(moved, 5); // echo the item data back
            await WritePacketAsync(encryptor, moved, ct);
            GD.Print("gs stub: item-moved confirmation sent");

            // 12. Skill list (C1 F3 11): two knight skills. Packed
            //     big-endian value: (number << 8) | (number & 7) | level << 3.
            var skills = new byte[6 + 2 * 4];
            skills[0] = 0xC1; skills[1] = (byte)skills.Length;
            skills[2] = 0xF3; skills[3] = 0x11; skills[4] = 2; skills[5] = 0;
            skills[6] = 0;   // quick slot 0
            skills[7] = 1;   // Falling Slash (#1)
            skills[8] = (1 & 7) | (0 << 3);
            skills[6 + 4] = 1; // quick slot 1
            skills[7 + 4] = 6; // Twisting Slash (#6)
            skills[8 + 4] = (6 & 7) | (2 << 3); // level 2
            await WritePacketAsync(encryptor, skills, ct);
            GD.Print("gs stub: skill list sent");

            // 13. Store list (C2 0x31): window type 0, two wares.
            var store = new byte[6 + 2 * 13];
            store[0] = 0xC2; store[1] = 0; store[2] = (byte)store.Length;
            store[3] = 0x31; store[4] = 0; store[5] = 2;
            store[6] = 0; store[7] = 2; store[6 + 6] = 0 << 4;        // Sword #2, group 0
            store[6 + 13] = 1; store[7 + 13] = 3; store[6 + 19] = 7 << 4; // Helm #3, group 7
            await WritePacketAsync(encryptor, store, ct);
            GD.Print("gs stub: store list sent");

            // 14. Buy: the client requests shop slot 0; the stub delivers the
            //     item into inventory slot 30 and charges 500 Zen.
            var buyRequest = await ReadPacketAsync(decryptor.Reader, ct);
            if (buyRequest[2] != 0x32)
            {
                GD.PushError($"gs stub: expected buy request, got {Convert.ToHexString(buyRequest[..Math.Min(8, buyRequest.Length)])}");
                return;
            }
            GD.Print($"gs stub: buy requested (shop slot {buyRequest[3]})");

            var bought = new byte[4 + 12];
            bought[0] = 0xC3; bought[1] = (byte)bought.Length; bought[2] = 0x32;
            bought[3] = 30;                 // inventory slot
            bought[4] = 2;                  // Sword #2
            bought[4 + 5] = 0 << 4;         // group 0
            await WritePacketAsync(encryptor, bought, ct);

            var money = new byte[8];
            money[0] = 0xC1; money[1] = 8; money[2] = 0x22; money[3] = 0xFE;
            money[4] = 0; money[5] = 0; money[6] = 0x0B; money[7] = 0xB8; // 3000 Zen (BE)
            await WritePacketAsync(encryptor, money, ct);
            GD.Print("gs stub: item bought + zen update sent");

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
            target[offset + 14] = 0; // status
            target[offset + 15] = (byte)(classNumber << 3); // appearance head: class<<3 | pose(0)
            target[offset + 16] = 0xDC; // skin/pose-ish byte, ignored by the parser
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

        // ServerLoadInfo entry (4 bytes) at offset 7 + index * 4:
        // ushort LE ServerId, byte LoadPercentage, 1 byte padding.
        private static void WriteServerLoad(byte[] response, int index, ushort id, byte load)
        {
            int offset = 7 + index * 4;
            response[offset] = (byte)id;
            response[offset + 1] = (byte)(id >> 8);
            response[offset + 2] = load;
        }
    }
}
