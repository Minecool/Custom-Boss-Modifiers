using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.ModOptions;
using CustomBossModifiers;
using HarmonyLib;
using Il2CppAssets.Scripts.Models.ServerEvents;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MelonLoader;

[assembly: MelonInfo(typeof(CustomBossModifiersMod), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace CustomBossModifiers;

public class CustomBossModifiersMod : BloonsTD6Mod
{
    public enum BaseDifficulty
    {
        Easy,
        Medium,
        Hard,
    }
    public enum GameMode
    {
        Standard,
        Reverse,
        Impoppable,
        Chimps,
        Deflation,
        HalfCash,
        Abr,
        Apopalypse,
    }
    
    public static readonly ModSettingCategory GameRules = new("Game Rules")
    {
        collapsed = true
    };
    
    public static readonly ModSettingEnum<BaseDifficulty> Difficulty = new(BaseDifficulty.Medium)
    {
        category = GameRules,
    };
    public static readonly ModSettingEnum<GameMode> Mode = new(GameMode.Standard)
    {
        category = GameRules,
    };
    public static readonly ModSettingInt MaxTowers = new(-1)
    {
        category = GameRules,
    };
    public static readonly ModSettingFloat RemoveableCostMultiplier = new(1)
    {
        category = GameRules,
    };
    public static readonly ModSettingFloat AbilityCooldownReductionMultiplier = new(1)
    {
        category = GameRules,
        displayName = "Ability Cooldown Rate Multiplier",
    };
    // Inverting because double negatives are annoying.
    public static readonly ModSettingBool AllowMonkeyKnowledge = new(true)
    {
        category = GameRules,
    };
    public static readonly ModSettingBool AllowSelling = new(true)
    {
        category = GameRules,
    };
    public static readonly ModSettingInt MaxParagons = new(-1)
    {
        category = GameRules,
    };
    public static readonly ModSettingInt Seed = new(-1)
    {
        category = GameRules,
        displayName = "Seed (-1 is random)"
    };

    public static readonly ModSettingCategory BloonModifiers = new("Bloon Modifiers")
    {
        collapsed = true
    };

    public static readonly ModSettingFloat BossHealthMultiplier = new(1)
    {
        category = BloonModifiers,
    };

    public static readonly ModSettingFloat BossSpeedMultiplier = new(1)
    {
        category = BloonModifiers,
    };
    public static readonly ModSettingFloat SpeedMultiplier = new(1)
    {
        category = BloonModifiers,
        displayName = "Bloon Speed Multiplier"
    };
    public static readonly ModSettingFloat MoabSpeedMultiplier = new(1)
    {
        category = BloonModifiers,
    };
    public static readonly ModSettingFloat MoabHealthMultiplier = new(1)
    {
        category = BloonModifiers,
    };
    public static readonly ModSettingFloat BloonHealthMultiplier = new(1)
    {
        category = BloonModifiers,
        displayName = "Ceramic Health Multiplier"

    };
    public static readonly ModSettingFloat RegrowRateMultiplier = new(1)
    {
        category = BloonModifiers,
    };
    public static readonly ModSettingBool AllCamo = new(false)
    {
        category = BloonModifiers,
    };
    public static readonly ModSettingBool AllRegen = new(false)
    {
        category = BloonModifiers,
    };
    
    public static readonly ModSettingCategory StartRules = new("Start Rules")
    {
        collapsed = true
    };
    
    public static readonly ModSettingInt Lives = new(-1)
    {
        category = StartRules,
    };
    public static readonly ModSettingInt MaxLives = new(-1)
    {
        category = StartRules,
    };
    public static readonly ModSettingInt Cash = new(-1)
    {
        category = StartRules,
    };
    public static readonly ModSettingInt Round = new(-1)
    {
        category = StartRules,
    };
    public static readonly ModSettingInt EndRound = new(140)
    {
        category = StartRules,
    };

    [HarmonyPatch(typeof(InGameData), nameof(InGameData.SetupBossChallenge))]
    private static class SetupBossChallenge
    {
        static void Prefix(ref DailyChallengeModel dcm)
        {
            dcm.difficulty = Difficulty.GetValue().ToString();
            dcm.mode = Mode.GetValue() switch
            {
                GameMode.Abr => "AlternateBloonsRounds",
                GameMode.Chimps => "Clicks",
                _ => Mode.GetValue().ToString()
            };
            dcm.maxTowers = MaxTowers;
            dcm.removeableCostMultiplier = RemoveableCostMultiplier;
            dcm.abilityCooldownReductionMultiplier = AbilityCooldownReductionMultiplier;
            dcm.disableMK = !AllowMonkeyKnowledge;
            dcm.disableSelling = !AllowSelling;
            dcm.maxParagons = MaxParagons;
            
            // While boss events are always seeded with "1", boss challenges seem to be random.
            if (Seed != -1)
            {
                dcm.seed = Seed;
            }
            
            var bm = dcm.bloonModifiers;
            bm.speedMultiplier = SpeedMultiplier;
            bm.moabSpeedMultiplier = MoabSpeedMultiplier;
            bm.bossSpeedMultiplier = BossSpeedMultiplier;
            bm.regrowRateMultiplier = RegrowRateMultiplier;
            bm.healthMultipliers.bloons = BloonHealthMultiplier;
            bm.healthMultipliers.moabs = MoabHealthMultiplier;
            bm.healthMultipliers.boss = BossHealthMultiplier;
            bm.allCamo = AllCamo;
            bm.allRegen = AllRegen;
            
            var sr = dcm.startRules;
            if (Lives != -1) sr.lives = Lives;
            if (MaxLives != -1) sr.maxLives = MaxLives;
            if (Cash != -1) sr.cash = Cash;
            sr.round = Round;
            sr.endRound = EndRound;
        }
    }
}