using System.Collections.Generic;
using Client.Main.Models;
using Slot = MuGodotClient.BmdCompositeCharacter.PartSlot;

namespace MuGodotClient
{
    internal readonly record struct NpcModelPart(Slot Slot, string Path);

    internal sealed record NpcVisualDefinition(
        string Name,
        string SkeletonPath,
        int IdleAction,
        int WalkAction,
        NpcModelPart[] Parts)
    {
        public static NpcVisualDefinition Single(string name, string path) =>
            new(name, path, 0, 1, []);

        public static NpcVisualDefinition MaleNpc(string name, int skin) => new(
            name, "NPC/Man01.bmd", 0, 1,
            [
                new(Slot.Body, $"NPC/ManUpper{skin:00}.bmd"),
                new(Slot.Helm, $"NPC/ManHead{skin:00}.bmd"),
                new(Slot.Gloves, $"NPC/ManGloves{skin:00}.bmd"),
                new(Slot.Boots, $"NPC/ManBoots{skin:00}.bmd"),
            ]);

        public static NpcVisualDefinition FemaleNpc(string name, int skin) => new(
            name, "NPC/Female01.bmd", 0, 1,
            [
                new(Slot.Body, $"NPC/FemaleUpper{skin:00}.bmd"),
                new(Slot.Helm, $"NPC/FemaleHead{skin:00}.bmd"),
                new(Slot.Pants, $"NPC/FemaleLower{skin:00}.bmd"),
                new(Slot.Boots, $"NPC/FemaleBoots{skin:00}.bmd"),
            ]);

        public static NpcVisualDefinition GirlNpc(string name, int skin) => new(
            name, "NPC/Girl01.bmd", 0, 1,
            [
                new(Slot.Body, $"NPC/GirlUpper{skin:00}.bmd"),
                new(Slot.Helm, $"NPC/GirlHead{skin:00}.bmd"),
                new(Slot.Pants, $"NPC/GirlLower{skin:00}.bmd"),
            ]);

        public static NpcVisualDefinition ArmoredMale(string name, int armor) => new(
            name, "Player/Player.bmd", (int)PlayerAction.PlayerStopMale, (int)PlayerAction.PlayerWalkMale,
            [
                new(Slot.Body, $"Player/ArmorMale{armor:00}.bmd"),
                new(Slot.Helm, $"Player/HelmMale{armor:00}.bmd"),
                new(Slot.Pants, $"Player/PantMale{armor:00}.bmd"),
                new(Slot.Gloves, $"Player/GloveMale{armor:00}.bmd"),
                new(Slot.Boots, $"Player/BootMale{armor:00}.bmd"),
            ]);
    }

    internal static class NpcModelCatalog
    {
        private static readonly Dictionary<ushort, NpcVisualDefinition> Definitions = new()
        {
            [223] = NpcVisualDefinition.MaleNpc("Senior", 1),
            [224] = NpcVisualDefinition.Single("Clerk", "NPC/NpcClerk.bmd"),
            [226] = NpcVisualDefinition.Single("Pet Trainer", "NPC/Breeder.bmd"),
            [229] = NpcVisualDefinition.ArmoredMale("Marlon", 10),
            [230] = NpcVisualDefinition.MaleNpc("Alex", 2),
            [231] = NpcVisualDefinition.Single("Thompson the Merchant", "NPC/DeviasTrader01.bmd"),
            [232] = NpcVisualDefinition.Single("Archangel", "NPC/BloodCastle01.bmd"),
            [233] = NpcVisualDefinition.Single("Messenger of Archangel", "NPC/BloodCastle02.bmd"),
            [234] = NpcVisualDefinition.Single("Goblin Gate", "Monster/Monster20.bmd"),
            [235] = NpcVisualDefinition.Single("Priestess Sevina", "NPC/Sevina01.bmd"),
            [236] = NpcVisualDefinition.ArmoredMale("Golden Archer", 10),
            [237] = NpcVisualDefinition.Single("Charon", "NPC/DevilNpc01.bmd"),
            [238] = NpcVisualDefinition.Single("Chaos Goblin", "NPC/MixNpc01.bmd"),
            [239] = NpcVisualDefinition.Single("Arena Guard", "NPC/Tournament01.bmd"),
            [240] = NpcVisualDefinition.Single("Baz the Vault Keeper", "NPC/Storage01.bmd"),
            [241] = NpcVisualDefinition.Single("Guild Master", "NPC/Master01.bmd"),
            [242] = NpcVisualDefinition.Single("Elf Lala", "NPC/ElfWizard01.bmd"),
            [243] = NpcVisualDefinition.Single("Eo the Craftsman", "NPC/ElfMerchant01.bmd"),
            [244] = NpcVisualDefinition.Single("Caren the Barmaid", "NPC/SnowMerchant01.bmd"),
            [245] = NpcVisualDefinition.Single("Izabel the Wizard", "NPC/SnowWizard01.bmd"),
            [246] = NpcVisualDefinition.Single("Zienna the Weapons Merchant", "NPC/SnowSmith01.bmd"),
            [247] = NpcVisualDefinition.ArmoredMale("Crossbow Guard", 10),
            [248] = NpcVisualDefinition.MaleNpc("Wandering Merchant Martin", 1),
            [249] = NpcVisualDefinition.ArmoredMale("Berdysh Guard", 10),
            [250] = NpcVisualDefinition.MaleNpc("Wandering Merchant Harold", 1),
            [251] = NpcVisualDefinition.Single("Hanzo the Blacksmith", "NPC/Smith01.bmd"),
            [253] = NpcVisualDefinition.GirlNpc("Potion Girl Amy", 1),
            [254] = NpcVisualDefinition.Single("Pasi the Mage", "NPC/Wizard01.bmd"),
            [255] = NpcVisualDefinition.FemaleNpc("Lumen the Barmaid", 2),
            [256] = NpcVisualDefinition.Single("Lahap", "NPC/npc_mulyak.bmd"),
            [257] = NpcVisualDefinition.ArmoredMale("Elf Soldier", 25),
            [258] = NpcVisualDefinition.ArmoredMale("Luke the Helper", 10),
            [371] = NpcVisualDefinition.ArmoredMale("Leo the Helper", 10),
            [379] = NpcVisualDefinition.Single("Fireworks Girl", "NPC/Wedding.bmd"),
            [385] = NpcVisualDefinition.Single("Mirage", "NPC/mirazu.bmd"),
            [406] = NpcVisualDefinition.Single("Priest Devin", "NPC/devin.bmd"),
            [407] = NpcVisualDefinition.Single("Werewolf Quarrel", "NPC/WereQuarrel.bmd"),
            [416] = NpcVisualDefinition.Single("Rhea", "NPC/rhea.bmd"),
            [492] = NpcVisualDefinition.Single("Moss the Gambler", "NPC/gambler_moss.bmd"),
            [540] = NpcVisualDefinition.Single("Lugard", "NPC/Lugard.bmd"),
            [543] = NpcVisualDefinition.Single("Gens Duprian Steward", "NPC/duprian.bmd"),
            [544] = NpcVisualDefinition.Single("Gens Vanert", "NPC/barnert.bmd"),
            [547] = NpcVisualDefinition.Single("Market Union Member Julia", "NPC/UnitedMarkedPlace_julia.bmd"),
            [566] = NpcVisualDefinition.Single("Mercenary Guild Felicia", "NPC/tersia.bmd"),
            [567] = NpcVisualDefinition.Single("Priestess Veina", "NPC/bena.bmd"),
            [568] = NpcVisualDefinition.Single("Wandering Merchant Zyro", "NPC/volvo.bmd"),
        };

        public static NpcVisualDefinition Resolve(ushort typeNumber)
        {
            if (Definitions.TryGetValue(typeNumber, out var visual))
                return visual;
            // 服务端 NPC 编号从 223 开始。对 S6 目录未收录的自定义或新版 NPC，
            // 使用完整的居民模型作为后备。
            return typeNumber >= 223
                ? NpcVisualDefinition.MaleNpc($"NPC {typeNumber}", 1)
                : null;
        }
    }
}
