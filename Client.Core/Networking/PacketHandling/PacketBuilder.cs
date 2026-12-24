using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using Client.Main.Core.Client;
using MUnique.OpenMU.Network.Packets;
using MUnique.OpenMU.Network.Packets.ClientToServer;
using MUnique.OpenMU.Network.Packets.ConnectServer;

namespace Client.Main.Networking.PacketHandling
{
    /// <summary>
    /// 构建用于游戏服务器和连接服务器通信的传出网络数据包。
    /// </summary>
    public static class PacketBuilder
    {
        // ──────────────────────── 游戏服务器数据包 ─────────────────────────

        /// <summary>
        /// 使用长密码格式构建登录数据包。
        /// </summary>
        public static int BuildLoginPacket(
            IBufferWriter<byte> writer,
            string username,
            string password,
            byte[] clientVersion,
            byte[] clientSerial,
            byte[] xor3Keys)
        {
            int length = LoginLongPassword.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new LoginLongPassword(memory);

            // 准备 Span 以避免内存分配。
            Span<byte> userSpan = stackalloc byte[packet.Username.Length];
            Span<byte> passSpan = stackalloc byte[packet.Password.Length];

            Encoding.ASCII.GetBytes(username, userSpan);
            Encoding.ASCII.GetBytes(password, passSpan);

            userSpan.CopyTo(packet.Username);
            passSpan.CopyTo(packet.Password);

            // 原地执行 XOR3 加密。
            EncryptXor3(packet.Username, xor3Keys);
            EncryptXor3(packet.Password, xor3Keys);

            packet.TickCount = (uint)Environment.TickCount;
            clientVersion.CopyTo(packet.ClientVersion);
            clientSerial.CopyTo(packet.ClientSerial);

            return length;
        }

        /// <summary>
        /// 构建请求角色列表的数据包。
        /// </summary>
        public static int BuildRequestCharacterListPacket(IBufferWriter<byte> writer)
        {
            int length = RequestCharacterList.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            _ = new RequestCharacterList(memory);
            return length;
        }

        /// <summary>
        /// 构建发送公共聊天消息的数据包。
        /// </summary>
        public static int BuildPublicChatMessagePacket(
            IBufferWriter<byte> writer,
            string characterName,
            string message)
        {
            int messageBytes = Encoding.UTF8.GetByteCount(message);
            int length = PublicChatMessage.GetRequiredSize(messageBytes);
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new PublicChatMessage(memory);

            packet.Character = characterName;
            packet.Message = message;
            return length;
        }

        /// <summary>
        /// 构建密语（私聊）数据包。
        /// </summary>
        public static int BuildWhisperMessagePacket(
            IBufferWriter<byte> writer,
            string receiverName,
            string message)
        {
            int messageBytes = Encoding.UTF8.GetByteCount(message);
            int length = WhisperMessage.GetRequiredSize(messageBytes);
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new WhisperMessage(memory);

            packet.ReceiverName = receiverName;
            packet.Message = message;
            return length;
        }

        /// <summary>
        /// 构建按名称选择角色的数据包。
        /// </summary>
        public static int BuildSelectCharacterPacket(
            IBufferWriter<byte> writer,
            string characterName)
        {
            int length = SelectCharacter.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new SelectCharacter(memory);

            packet.Name = characterName;
            return length;
        }

        /// <summary>
        /// 构建带指定登出类型的登出请求数据包。
        /// </summary>
        public static int BuildLogoutRequestPacket(
            IBufferWriter<byte> writer,
            LogOutType type)
        {
            int length = LogOut.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new LogOut(memory);

            packet.Type = type;
            return length;
        }

        public static int BuildClientReadyAfterMapChangePacket(IBufferWriter<byte> writer)
        {
            int length = ClientReadyAfterMapChange.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            _ = new ClientReadyAfterMapChange(memory);
            return length;
        }

        /// <summary>
        /// 构建瞬间移动（传送）请求数据包。
        /// </summary>
        public static int BuildInstantMoveRequestPacket(
            IBufferWriter<byte> writer,
            byte x,
            byte y)
        {
            int length = InstantMoveRequest.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new InstantMoveRequest(memory);

            packet.TargetX = x;
            packet.TargetY = y;
            return length;
        }

        /// <summary>
        /// 构建包含方向步序列的行走请求数据包。
        /// </summary>
        public static int BuildWalkRequestPacket(
            IBufferWriter<byte> writer,
            byte startX,
            byte startY,
            byte[] path)
        {
            if (path == null || path.Length == 0)
                return 0;

            int stepsBytes = (path.Length + 1) / 2;
            int length = WalkRequest.GetRequiredSize(stepsBytes);
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new WalkRequest(memory);

            packet.SourceX = startX;
            packet.SourceY = startY;
            packet.StepCount = (byte)path.Length;
            packet.TargetRotation = path[path.Length - 1];

            var directions = packet.Directions;
            int idx = 0;
            for (int i = 0; i < stepsBytes; i++)
            {
                byte high = idx < path.Length ? path[idx++] : (byte)0x0F;
                byte low = idx < path.Length ? path[idx++] : (byte)0x0F;
                directions[i] = (byte)((high << 4) | (low & 0x0F));
            }

            return length;
        }

        /// <summary>
        /// 构建按 ID 请求拾取道具的数据包。
        /// </summary>
        public static int BuildPickupItemRequestPacket(
            IBufferWriter<byte> writer,
            ushort itemId,
            TargetProtocolVersion version)
        {
            if (version == TargetProtocolVersion.Version097 ||
                version == TargetProtocolVersion.Season6)
            {
                int length = PickupItemRequest.Length;
                var memory = writer.GetMemory(length).Slice(0, length);
                var packet = new PickupItemRequest(memory);
                packet.ItemId = itemId;
                return length;
            }
            else
            {
                int length = PickupItemRequest075.Length;
                var memory = writer.GetMemory(length).Slice(0, length);
                var packet = new PickupItemRequest075(memory);
                packet.ItemId = itemId;
                return length;
            }
        }

        /// <summary>
        /// 构建请求将背包道具丢到地图指定地块的数据包。
        /// </summary>
        /// <param name="writer">缓冲区写入器。</param>
        /// <param name="tileX">目标地块在地图上的 X 坐标。</param>
        /// <param name="tileY">目标地块在地图上的 Y 坐标。</param>
        /// <param name="inventorySlot">背包槽位索引，包含服务端偏移。</param>
        /// <returns>构建出的数据包长度。</returns>
        public static int BuildDropItemRequestPacket(
            IBufferWriter<byte> writer,
            byte tileX,
            byte tileY,
            byte inventorySlot)
        {
            int length = DropItemRequest.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new DropItemRequest(memory);
            packet.TargetX = tileX;
            packet.TargetY = tileY;
            packet.ItemSlot = inventorySlot;
            return length;
        }

        /// <summary>
        /// 构建请求播放动画或转向的数据包。
        /// </summary>
        public static int BuildAnimationRequestPacket(
            IBufferWriter<byte> writer,
            byte rotation,
            byte animationNumber)
        {
            int length = AnimationRequest.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new AnimationRequest(memory);

            packet.Rotation = rotation;
            packet.AnimationNumber = animationNumber;
            return length;
        }

        /// <summary>
        /// 构建包含道具数据的 ItemMoveRequest，通常用于 Season 6。
        /// </summary>
        /// <param name="writer">输出写入器。</param>
        /// <param name="fromStorage">源存储类型。</param>
        /// <param name="fromSlot">源槽位。</param>
        /// <param name="itemData">道具原始数据，S6 中预期长度为 12 字节。</param>
        /// <param name="toStorage">目标存储类型。</param>
        /// <param name="toSlot">目标槽位。</param>
        /// <returns>数据包长度。</returns>
        public static int BuildItemMoveRequestPacket(
            IBufferWriter<byte> writer,
            ItemStorageKind fromStorage,
            byte fromSlot,
            ReadOnlySpan<byte> itemData,
            ItemStorageKind toStorage,
            byte toSlot)
        {
            int length = ItemMoveRequest.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new ItemMoveRequest(memory);
            packet.FromStorage = fromStorage;
            packet.FromSlot = fromSlot;
            // ItemData 必须能放入数据包缓冲区，S6 中预期为 12 字节。
            var dest = packet.ItemData;
            itemData.Slice(0, Math.Min(dest.Length, itemData.Length)).CopyTo(dest);
            packet.ToStorage = toStorage;
            packet.ToSlot = toSlot;
            return length;
        }

        /// <summary>
        /// 构建精简的 ItemMoveRequestExtended，仅包含存储类型和槽位。
        /// </summary>
        public static int BuildItemMoveRequestExtendedPacket(
            IBufferWriter<byte> writer,
            ItemStorageKind fromStorage,
            byte fromSlot,
            ItemStorageKind toStorage,
            byte toSlot)
        {
            int length = ItemMoveRequestExtended.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new ItemMoveRequestExtended(memory);
            packet.FromStorage = fromStorage;
            packet.FromSlot = fromSlot;
            packet.ToStorage = toStorage;
            packet.ToSlot = toSlot;
            return length;
        }


        /// <summary>
        /// 使用 TargetedSkill 构建技能使用请求数据包。
        /// </summary>
        public static int BuildSkillRequestPacket(
            IBufferWriter<byte> writer,
            ushort skillId,
            ushort targetId)
        {
            int length = TargetedSkill.Length;
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new TargetedSkill(memory);

            packet.SkillId = skillId;
            packet.TargetId = targetId;

            return length;
        }


        /// <summary>
        /// 构建用于 Season 6+ 的范围技能命中数据包以结算伤害（C3 DB）。
        /// </summary>
        public static int BuildAreaSkillHitPacket(
            IBufferWriter<byte> writer,
            ushort skillId,
            byte targetX,
            byte targetY,
            byte hitCounter,
            IReadOnlyList<ushort> targetIds,
            byte animationCounter)
        {
            int targetCount = Math.Min(targetIds?.Count ?? 0, byte.MaxValue);
            int length = AreaSkillHit.GetRequiredSize(targetCount);
            var memory = writer.GetMemory(length).Slice(0, length);
            var packet = new AreaSkillHit(memory);

            packet.SkillId = skillId;
            packet.TargetX = targetX;
            packet.TargetY = targetY;
            packet.HitCounter = hitCounter;
            packet.TargetCount = (byte)targetCount;

            for (int i = 0; i < targetCount; i++)
            {
                var target = packet[i];
                target.TargetId = targetIds[i];
                target.AnimationCounter = animationCounter;
            }

            return length;
        }


        // ──────────────────────────── 辅助方法 ─────────────────────────────

        /// <summary>
        /// 对传入的 Span 原地执行 XOR-3 加密。
        /// </summary>
        private static void EncryptXor3(Span<byte> data, byte[] xor3Keys)
        {
            for (int i = 0; i < data.Length; i++)
            {
                data[i] ^= xor3Keys[i % 3];
            }
        }
    }
}
