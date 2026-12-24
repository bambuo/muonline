using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Client.Main.Core.Utilities;
using Godot;
using MUnique.OpenMU.Network.Packets;
using PlayerAction = Client.Main.Models.PlayerAction;

namespace MuGodotClient
{
    /// <summary>
    /// 为主角、选角预览和场景中的其他玩家加载骨骼、防具、左右手武器、翅膀，
    /// 并把外观/背包中的装备等级、卓越、古代信息传给渲染层。
    /// </summary>
    internal static class PlayerAppearanceLoader
    {
        internal readonly record struct LoadedPlayerAppearance(
            int Parts, string Weapon, int SetNumber, int CharacterClassNumber,
            string LeftHand = "", string Wings = "", int VehicleIndex = -1, string FollowerPet = "");

        private readonly record struct EquippedItem(byte Group, byte Number, int Level, bool Excellent, bool Ancient);
        private readonly record struct PartVisual(string Path, int Level, bool Excellent, bool Ancient);

        public static Task<LoadedPlayerAppearance> LoadAsync(BmdCompositeCharacter actor, string dataRoot,
            byte[] appearance, CharacterClassNumber fallbackClass = CharacterClassNumber.DarkKnight,
            IReadOnlyDictionary<byte, byte[]> inventory = null, bool fallbackWeapon = true,
            bool clearExisting = false, int wingItemOverride = -1, int vehicleOverride = -1)
        {
            var look = appearance != null && appearance.Length >= 18
                ? AppearanceDecoder.Decode(appearance.AsSpan())
                : DecodedAppearance.Empty;
            return LoadCoreAsync(actor, dataRoot, look, fallbackClass, inventory, fallbackWeapon, clearExisting,
                wingItemOverride, vehicleOverride);
        }

        /// <summary>用于已经解析为 DecodedAppearance 的场景角色（其他玩家/离线示例）。</summary>
        public static Task<LoadedPlayerAppearance> LoadDecodedAsync(BmdCompositeCharacter actor, string dataRoot,
            DecodedAppearance look, CharacterClassNumber fallbackClass = CharacterClassNumber.DarkKnight)
        {
            return LoadCoreAsync(actor, dataRoot, look, fallbackClass, null, false, false, -1, -1);
        }

        private static async Task<LoadedPlayerAppearance> LoadCoreAsync(BmdCompositeCharacter actor, string dataRoot,
            DecodedAppearance look, CharacterClassNumber fallbackClass,
            IReadOnlyDictionary<byte, byte[]> inventory, bool fallbackWeapon, bool clearExisting,
            int wingItemOverride, int vehicleOverride)
        {
            if (clearExisting)
                actor.ClearParts();
            await actor.LoadSkeletonAsync(Path.Combine(dataRoot, "Player", "player.bmd"));

            int classNumber = look.CharacterClassNumber >= 0
                ? look.CharacterClassNumber
                : (int)fallbackClass;
            var resolvedClass = (CharacterClassNumber)classNumber;
            bool fullAncient = look.FullAncientSet;

            // --- 五个防具槽位 -----------------------------------------------------
            int parts = 0;
            parts += await AddArmorPartAsync(actor, dataRoot, inventory,
                BmdCompositeCharacter.PartSlot.Helm, 2, "Helm",
                look.Helm, look.HelmLevel, look.HelmExcellent, look.HelmAncient, fullAncient) ? 1 : 0;
            parts += await AddArmorPartAsync(actor, dataRoot, inventory,
                BmdCompositeCharacter.PartSlot.Body, 3, "Armor",
                look.Armor, look.ArmorLevel, look.ArmorExcellent, look.ArmorAncient, fullAncient) ? 1 : 0;
            parts += await AddArmorPartAsync(actor, dataRoot, inventory,
                BmdCompositeCharacter.PartSlot.Pants, 4, "Pant",
                look.Pants, look.PantsLevel, look.PantsExcellent, look.PantsAncient, fullAncient) ? 1 : 0;
            parts += await AddArmorPartAsync(actor, dataRoot, inventory,
                BmdCompositeCharacter.PartSlot.Gloves, 5, "Glove",
                look.Gloves, look.GlovesLevel, look.GlovesExcellent, look.GlovesAncient, fullAncient) ? 1 : 0;
            parts += await AddArmorPartAsync(actor, dataRoot, inventory,
                BmdCompositeCharacter.PartSlot.Boots, 6, "Boot",
                look.Boots, look.BootsLevel, look.BootsExcellent, look.BootsAncient, fullAncient) ? 1 : 0;

            int setNumber = look.Armor > 0 ? look.Armor
                : look.Helm > 0 ? look.Helm
                : look.Pants > 0 ? look.Pants
                : look.Gloves > 0 ? look.Gloves
                : look.Boots;
            if (parts < 3)
            {
                setNumber = FallbackSet(look.CharacterClassNumber >= 0 ? resolvedClass : fallbackClass);
                parts = await AddMaleSetAsync(actor, dataRoot, setNumber);
            }

            // --- 右手（主武器）----------------------------------------------------
            string weapon = null;
            var rightEffect = ItemMaterialOptions.None;
            bool hasRightWeapon = IsRidingWeapon(inventory, 1, look.RightHand, look.RightHandGroup);
            if (TryResolveHandVisual(dataRoot, inventory, 1, look.RightHand, look.RightHandGroup,
                    look.RightHandLevel, look.RightHandExcellent, look.RightHandAncient, out var rightVisual))
            {
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Weapon2, rightVisual.Path);
                actor.SetPartEffect(BmdCompositeCharacter.PartSlot.Weapon2, rightVisual.Level,
                    rightVisual.Excellent, rightVisual.Ancient, fullAncient);
                weapon = Path.GetFileName(rightVisual.Path);
                rightEffect = new ItemMaterialOptions(rightVisual.Level, rightVisual.Excellent, rightVisual.Ancient, fullAncient);
            }
            else if (fallbackWeapon)
            {
                string fallback = Path.Combine(dataRoot, "Item", "Sword06.bmd");
                if (File.Exists(fallback))
                {
                    await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Weapon2, fallback);
                    weapon = Path.GetFileName(fallback);
                }
            }

            // --- 左手（副手武器/盾牌）---------------------------------------------
            string leftWeapon = null;
            bool hasLeftWeapon = IsRidingWeapon(inventory, 0, look.LeftHand, look.LeftHandGroup);
            if (TryResolveHandVisual(dataRoot, inventory, 0, look.LeftHand, look.LeftHandGroup,
                    look.LeftHandLevel, look.LeftHandExcellent, look.LeftHandAncient, out var leftVisual))
            {
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Weapon1, leftVisual.Path);
                actor.SetPartEffect(BmdCompositeCharacter.PartSlot.Weapon1, leftVisual.Level,
                    leftVisual.Excellent, leftVisual.Ancient, fullAncient);
                leftWeapon = Path.GetFileName(leftVisual.Path);
            }

            // --- 翅膀/披风 --------------------------------------------------------
            string wingFile = null;
            string wingPath = ResolveWingPathForLook(dataRoot, inventory, look, classNumber, wingItemOverride);
            if (wingPath != null)
            {
                await actor.AddPartAsync(BmdCompositeCharacter.PartSlot.Wings, wingPath);
                wingFile = Path.GetFileName(wingPath);
            }

            // --- 坐骑/可骑乘宠物 --------------------------------------------------
            int vehicleIndex = ResolveVehicleIndex(look, inventory, vehicleOverride);
            bool wasMounted = actor.VehicleIndex >= 0;
            if (vehicleIndex >= 0)
            {
                var riding = ResolveRidingActions(vehicleIndex, classNumber, hasRightWeapon, hasLeftWeapon);
                actor.SetRidingActions(riding.Idle, riding.Walk, riding.Run, riding.Attack);
                actor.IdleActionIndex = riding.Idle;
                actor.WalkActionIndex = riding.Walk;
                await actor.SetMountAsync(vehicleIndex, dataRoot);
                if (GodotObject.IsInstanceValid(actor))
                    actor.ActionIndex = riding.Idle;
            }
            else
            {
                actor.ResetRidingActions();
                actor.ClearMount();
                if (wasMounted)
                {
                    actor.IdleActionIndex = 4;
                    actor.WalkActionIndex = 17;
                    actor.ActionIndex = 4;
                }
            }

            // --- 非骑乘跟随宠物 --------------------------------------------------
            string followerName = string.Empty;
            int followerIndex = vehicleIndex >= 0 ? -1 : ResolveFollowerHelperIndex(dataRoot, look, inventory);
            if (followerIndex >= 0 && FollowerPetCatalog.Resolve(dataRoot, followerIndex) is { } follower)
            {
                await actor.SetFollowerPetAsync(follower, dataRoot);
                followerName = follower.Name;
            }
            else
            {
                actor.ClearFollowerPet();
            }

            GD.Print($"appearance: class={classNumber} set={setNumber} parts={parts} " +
                     $"weapon={weapon ?? "-"} left={leftWeapon ?? "-"} wings={wingFile ?? "-"} " +
                     $"rightFx={rightEffect.Level}/{rightEffect.Excellent}/{rightEffect.Ancient} " +
                     $"mount={vehicleIndex} follower={followerName}");

            return new LoadedPlayerAppearance(parts, weapon ?? string.Empty, setNumber, classNumber,
                leftWeapon ?? string.Empty, wingFile ?? string.Empty, vehicleIndex, followerName);
        }

        private static async Task<bool> AddArmorPartAsync(BmdCompositeCharacter actor, string dataRoot,
            IReadOnlyDictionary<byte, byte[]> inventory,
            BmdCompositeCharacter.PartSlot slot, byte inventorySlot, string prefix,
            int lookNumber, int lookLevel, bool lookExcellent, bool lookAncient, bool fullAncient)
        {
            PartVisual visual;
            if (inventory != null && TryReadInventory(inventory, inventorySlot, out var item))
            {
                string path = ItemIconLoader.ResolveModelPath(dataRoot, item.Group, item.Number);
                if (path != null)
                {
                    visual = new PartVisual(PreferPlayerVariant(dataRoot, path), item.Level, item.Excellent, item.Ancient);
                    await actor.AddPartAsync(slot, visual.Path);
                    actor.SetPartEffect(slot, visual.Level, visual.Excellent, visual.Ancient, fullAncient);
                    return true;
                }
            }

            if (lookNumber > 0)
            {
                string path = AppearanceDecoder.ResolveArmorPart(dataRoot, prefix, lookNumber);
                if (path != null)
                {
                    visual = new PartVisual(path, lookLevel, lookExcellent, lookAncient);
                    await actor.AddPartAsync(slot, path);
                    actor.SetPartEffect(slot, visual.Level, visual.Excellent, visual.Ancient, fullAncient);
                    return true;
                }
            }
            return false;
        }

        private static bool TryResolveHandVisual(string dataRoot, IReadOnlyDictionary<byte, byte[]> inventory,
            byte inventorySlot, int lookNumber, int lookGroup, int lookLevel, bool lookExcellent, bool lookAncient,
            out PartVisual visual)
        {
            visual = default;
            if (inventory != null && TryReadInventory(inventory, inventorySlot, out var item))
            {
                string path = ItemIconLoader.ResolveModelPath(dataRoot, item.Group, item.Number);
                if (path != null)
                {
                    visual = new PartVisual(path, item.Level, item.Excellent, item.Ancient);
                    return true;
                }
            }
            if (lookNumber > 0)
            {
                string path = AppearanceDecoder.ResolveWeaponPart(dataRoot, lookNumber, lookGroup);
                if (path != null)
                {
                    visual = new PartVisual(path, lookLevel, lookExcellent, lookAncient);
                    return true;
                }
            }
            return false;
        }

        private static bool TryReadInventory(IReadOnlyDictionary<byte, byte[]> inventory, byte slot, out EquippedItem item)
        {
            item = default;
            if (inventory == null || !inventory.TryGetValue(slot, out byte[] data) || data == null || data.Length < 6)
                return false;
            byte number = data[0];
            byte group = (byte)(data[5] >> 4);
            if (number == 0xFF || group == 0x0F)
                return false;
            int level = (data[1] >> 3) & 0x0F;
            bool excellent = data.Length > 3 && (data[3] & 0x3F) != 0;
            bool ancient = data.Length > 4 && (data[4] & 0x0F) != 0;
            item = new EquippedItem(group, number, level, excellent, ancient);
            return true;
        }

        /// <summary>
        /// 判断某个手部槽位是否实际持有可用于骑乘动作选择的武器。
        /// 与 MonoGame 基准一致：盾牌以及箭矢、弩箭等弹药不计入武器。
        /// </summary>
        /// <param name="inventory">角色背包数据；远程角色的外观回退路径可以为 <see langword="null"/>。</param>
        /// <param name="inventorySlot">手部槽位编号。</param>
        /// <param name="lookNumber">外观数据中的道具编号。</param>
        /// <param name="lookGroup">外观数据中的道具组。</param>
        /// <returns>该槽位持有武器时返回 <see langword="true"/>，持有盾牌、弹药或空槽时返回 <see langword="false"/>。</returns>
        private static bool IsRidingWeapon(IReadOnlyDictionary<byte, byte[]> inventory, byte inventorySlot,
            int lookNumber, int lookGroup)
        {
            byte group;
            short number;
            if (inventory != null && TryReadInventory(inventory, inventorySlot, out var item))
            {
                group = item.Group;
                number = item.Number;
            }
            else
            {
                if (lookNumber <= 0 || lookGroup < 0 || lookGroup > byte.MaxValue)
                    return false;

                group = (byte)lookGroup;
                number = (short)lookNumber;
            }

            // 0-5 为武器组；6 为盾牌，其他组为防具、翅膀、宠物或装饰品。
            if (group > 5)
                return false;

            if (group == 4)
            {
                string name = ItemDatabase.GetItemDefinition(group, number)?.Name;
                if (string.Equals(name, "Arrow", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(name, "Bolt", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }

        private static string PreferPlayerVariant(string dataRoot, string itemPath)
        {
            string fileName = Path.GetFileName(itemPath);
            if (string.IsNullOrEmpty(fileName))
                return itemPath;
            string playerPath = Path.Combine(dataRoot, "Player", fileName);
            return File.Exists(playerPath) ? playerPath : itemPath;
        }

        private static string ResolveWingPathForLook(string dataRoot, IReadOnlyDictionary<byte, byte[]> inventory,
            DecodedAppearance look, int characterClassNumber, int wingItemOverride)
        {
            if (wingItemOverride >= 0)
                return ResolveWingPath(dataRoot, wingItemOverride);
            if (inventory != null && TryReadInventory(inventory, 7, out var wingItem) && wingItem.Group == 12)
            {
                string path = ResolveWingPath(dataRoot, wingItem.Number);
                if (path != null)
                    return path;
            }
            if (!look.HasWings)
                return null;
            int index = ResolveWingItemIndex(look, characterClassNumber);
            return index >= 0 ? ResolveWingPath(dataRoot, index) : null;
        }

        /// <summary>Season 6 appearance wing bits → group 12 item index（移植自 PlayerObject.TryMapWingAppearanceToItemIndex）。</summary>
        internal static int ResolveWingItemIndex(DecodedAppearance look, int characterClassNumber)
        {
            if (!look.HasWings)
                return -1;
            if (look.WingItemIndex >= 0)
                return look.WingItemIndex;

            bool darkLord = characterClassNumber == (int)CharacterClassNumber.DarkLord
                || characterClassNumber == (int)CharacterClassNumber.LordEmperor;
            if (darkLord && look.WingLevel == 2 && look.WingType == 5)
                return ItemDatabase.GetItemDefinition(12, 30) != null ? 30 : 40;

            short[] tier = look.WingLevel switch
            {
                1 => [0, 1, 2, 3, 4, 5, 6],
                2 => [3, 4, 5, 6, 42],
                3 => [36, 37, 38, 39, 40, 41, 43],
                _ => Array.Empty<short>(),
            };
            int typeIndex = look.WingType - 1;
            return typeIndex >= 0 && typeIndex < tier.Length ? tier[typeIndex] : -1;
        }

        private static string ResolveWingPath(string dataRoot, int itemIndex)
        {
            if (itemIndex < 0)
                return null;
            if (itemIndex == 30)
            {
                string robe = Path.Combine(dataRoot, "Item", "DarkLordRobe02.bmd");
                if (File.Exists(robe))
                    return robe;
                robe = Path.Combine(dataRoot, "Item", "DarkLordRobe.bmd");
                if (File.Exists(robe))
                    return robe;
            }
            string direct = ItemIconLoader.ResolveDefinitionModelPath(dataRoot, 12, (short)itemIndex);
            if (direct != null)
                return direct;
            return itemIndex <= byte.MaxValue
                ? ItemIconLoader.ResolveModelPath(dataRoot, 12, (byte)itemIndex)
                : null;
        }

        private readonly record struct RidingActions(int Idle, int Walk, int Run, int Attack);

        private static int ResolveVehicleIndex(DecodedAppearance look,
            IReadOnlyDictionary<byte, byte[]> inventory, int vehicleOverride)
        {
            if (vehicleOverride >= 0)
                return MountCatalog.Resolve(vehicleOverride) != null ? vehicleOverride : -1;

            if (inventory != null && TryReadInventory(inventory, 8, out var pet) && pet.Group == 13)
            {
                switch (pet.Number)
                {
                    case 2: return 7;  // 尤尼里亚之角
                    case 3: return 8;  // 迪诺兰特之角
                    case 4: return 0;  // 暗黑马
                    case 37: return ResolveFenrirColor(look);
                }
            }

            if (look.HasDarkHorse)
                return 0;
            if (look.HasFenrir)
                return ResolveFenrirColor(look);
            if (look.HasDinorant)
                return 8;

            return look.PetItemIndex switch
            {
                2 => 7,
                3 => 8,
                4 => 0,
                37 => ResolveFenrirColor(look),
                _ => -1,
            };
        }

        private static int ResolveFenrirColor(DecodedAppearance look)
        {
            if (look.HasBlackFenrir) return 11;
            if (look.HasBlueFenrir) return 12;
            if (look.HasGoldFenrir) return 13;
            return 14; // 默认红色
        }

        private static bool IsMountHelperIndex(int helperIndex) => helperIndex is 2 or 3 or 4 or 37;

        private static int ResolveFollowerHelperIndex(string dataRoot, DecodedAppearance look,
            IReadOnlyDictionary<byte, byte[]> inventory)
        {
            if (inventory != null && TryReadInventory(inventory, 8, out var pet) && pet.Group == 13)
            {
                if (IsMountHelperIndex(pet.Number))
                    return -1;
                return FollowerPetCatalog.Resolve(dataRoot, pet.Number) != null ? pet.Number : -1;
            }
            int petIndex = look.PetItemIndex;
            if (petIndex <= 0 || IsMountHelperIndex(petIndex))
                return -1;
            return FollowerPetCatalog.Resolve(dataRoot, petIndex) != null ? petIndex : -1;
        }

        private static RidingActions ResolveRidingActions(int vehicleIndex, int classNumber,
            bool hasRightWeapon, bool hasLeftWeapon)
        {
            if (vehicleIndex is >= 11 and <= 18)
            {
                bool rage = classNumber == (int)CharacterClassNumber.RageFighter
                    || classNumber == (int)CharacterClassNumber.FistMaster;
                bool dual = hasRightWeapon && hasLeftWeapon;
                if (rage)
                {
                    return new RidingActions(
                        dual ? (int)PlayerAction.PlayerRageFenrirStandTwoSword
                            : hasRightWeapon ? (int)PlayerAction.PlayerRageFenrirStandOneRight
                            : hasLeftWeapon ? (int)PlayerAction.PlayerRageFenrirStandOneLeft
                            : (int)PlayerAction.PlayerRageFenrirStand,
                        dual ? (int)PlayerAction.PlayerRageFenrirWalkTwoSword
                            : hasRightWeapon ? (int)PlayerAction.PlayerRageFenrirWalkOneRight
                            : hasLeftWeapon ? (int)PlayerAction.PlayerRageFenrirWalkOneLeft
                            : (int)PlayerAction.PlayerRageFenrirWalk,
                        dual ? (int)PlayerAction.PlayerRageFenrirRunTwoSword
                            : hasRightWeapon ? (int)PlayerAction.PlayerRageFenrirRunOneRight
                            : hasLeftWeapon ? (int)PlayerAction.PlayerRageFenrirRunOneLeft
                            : (int)PlayerAction.PlayerRageFenrirRun,
                        (int)PlayerAction.PlayerRageFenrirAttackRight);
                }
                return new RidingActions(
                    dual ? (int)PlayerAction.PlayerFenrirStandTwoSword
                        : hasRightWeapon ? (int)PlayerAction.PlayerFenrirStandOneRight
                        : hasLeftWeapon ? (int)PlayerAction.PlayerFenrirStandOneLeft
                        : (int)PlayerAction.PlayerFenrirStand,
                    dual ? (int)PlayerAction.PlayerFenrirWalkTwoSword
                        : hasRightWeapon ? (int)PlayerAction.PlayerFenrirWalkOneRight
                        : hasLeftWeapon ? (int)PlayerAction.PlayerFenrirWalkOneLeft
                        : (int)PlayerAction.PlayerFenrirWalk,
                    ResolveFenrirRunAction(classNumber, hasRightWeapon, hasLeftWeapon),
                    dual ? (int)PlayerAction.PlayerFenrirAttackTwoSword
                        : (hasRightWeapon || hasLeftWeapon) ? (int)PlayerAction.PlayerFenrirAttackOneSword
                        : (int)PlayerAction.PlayerFenrirAttack);
            }

            if (vehicleIndex == 0)
            {
                return new RidingActions(
                    (int)PlayerAction.PlayerStopRideHorse,
                    (int)PlayerAction.PlayerRunRideHorse,
                    (int)PlayerAction.PlayerRunRideHorse,
                    (int)PlayerAction.PlayerAttackRideHorseSword);
            }

            bool armed = hasRightWeapon || hasLeftWeapon;
            return new RidingActions(
                armed ? (int)PlayerAction.PlayerStopRideWeapon : (int)PlayerAction.PlayerStopRide,
                armed ? (int)PlayerAction.PlayerRunRideWeapon : (int)PlayerAction.PlayerRunRide,
                armed ? (int)PlayerAction.PlayerRunRideWeapon : (int)PlayerAction.PlayerRunRide,
                (int)PlayerAction.PlayerAttackRideSword);
        }

        /// <summary>按原版分类规则选择非狂战士的芬里尔奔跑动作。</summary>
        private static int ResolveFenrirRunAction(int classNumber, bool hasRightWeapon, bool hasLeftWeapon)
        {
            bool elf = classNumber == (int)CharacterClassNumber.FairyElf
                || classNumber == (int)CharacterClassNumber.MuseElf
                || classNumber == (int)CharacterClassNumber.HighElf;
            bool wizard = classNumber == (int)CharacterClassNumber.DarkWizard
                || classNumber == (int)CharacterClassNumber.SoulMaster
                || classNumber == (int)CharacterClassNumber.GrandMaster;

            if (hasRightWeapon && hasLeftWeapon)
            {
                return elf ? (int)PlayerAction.PlayerFenrirRunTwoSwordElf
                    : wizard ? (int)PlayerAction.PlayerFenrirRunTwoSwordMagom
                    : (int)PlayerAction.PlayerFenrirRunTwoSword;
            }

            if (hasRightWeapon)
            {
                return elf ? (int)PlayerAction.PlayerFenrirRunOneRightElf
                    : wizard ? (int)PlayerAction.PlayerFenrirRunOneRightMagom
                    : (int)PlayerAction.PlayerFenrirRunOneRight;
            }

            if (hasLeftWeapon)
            {
                return elf ? (int)PlayerAction.PlayerFenrirRunOneLeftElf
                    : wizard ? (int)PlayerAction.PlayerFenrirRunOneLeftMagom
                    : (int)PlayerAction.PlayerFenrirRunOneLeft;
            }

            return elf ? (int)PlayerAction.PlayerFenrirRunElf
                : wizard ? (int)PlayerAction.PlayerFenrirRunMagom
                : (int)PlayerAction.PlayerFenrirRun;
        }

        private static async Task<int> AddMaleSetAsync(BmdCompositeCharacter actor, string dataRoot, int setNumber)
        {
            var slots = new[]
            {
                (BmdCompositeCharacter.PartSlot.Body, $"ArmorMale{setNumber:D2}.bmd"),
                (BmdCompositeCharacter.PartSlot.Helm, $"HelmMale{setNumber:D2}.bmd"),
                (BmdCompositeCharacter.PartSlot.Pants, $"PantMale{setNumber:D2}.bmd"),
                (BmdCompositeCharacter.PartSlot.Gloves, $"GloveMale{setNumber:D2}.bmd"),
                (BmdCompositeCharacter.PartSlot.Boots, $"BootMale{setNumber:D2}.bmd"),
            };
            int parts = 0;
            foreach (var (slot, fileName) in slots)
            {
                string path = Path.Combine(dataRoot, "Player", fileName);
                if (!File.Exists(path))
                    continue;
                await actor.AddPartAsync(slot, path);
                parts++;
            }
            return parts;
        }

        private static int FallbackSet(CharacterClassNumber characterClass) => characterClass switch
        {
            CharacterClassNumber.DarkWizard or CharacterClassNumber.SoulMaster
                or CharacterClassNumber.GrandMaster => 17,
            CharacterClassNumber.FairyElf or CharacterClassNumber.MuseElf
                or CharacterClassNumber.HighElf => 20,
            CharacterClassNumber.DarkLord or CharacterClassNumber.LordEmperor => 25,
            CharacterClassNumber.MagicGladiator or CharacterClassNumber.DuelMaster => 29,
            CharacterClassNumber.RageFighter or CharacterClassNumber.FistMaster => 28,
            _ => 10,
        };
    }
}

