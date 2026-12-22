using KnockedDownHeroesInfluencesTroops.Core;

namespace KnockedDownHeroesInfluencesTroops.Missions;

// How much morale changes and for whom, by the attacker's role and the fallen one's role.
// The setting hints describe the same table to the player: change both together.
internal static class MoraleRules
{
    internal static int GetLoss(BattleRole attacker, BattleRole fallen) => (attacker, fallen) switch
    {
        (BattleRole.Troop, BattleRole.UnassignedHero) => ModSettings.MoraleChangeWhenTroopKillsUnassignedHero,
        (BattleRole.Troop, BattleRole.Captain) => ModSettings.MoraleChangeWhenTroopKillsCaptainHero,
        (BattleRole.Troop, BattleRole.General) => ModSettings.MoraleChangeWhenTroopKillsGeneralHero,
        (BattleRole.UnassignedHero, BattleRole.UnassignedHero) => ModSettings.MoraleChangeWhenUnassignedHeroKillsUnassignedHero,
        (BattleRole.UnassignedHero, BattleRole.Captain) => ModSettings.MoraleChangeWhenUnassignedHeroKillsCaptainHero,
        (BattleRole.UnassignedHero, BattleRole.General) => ModSettings.MoraleChangeWhenUnassignedHeroKillsGeneralHero,
        (BattleRole.Captain, BattleRole.UnassignedHero) => ModSettings.MoraleChangeWhenCaptainHeroKillsUnassignedHero,
        (BattleRole.Captain, BattleRole.Captain) => ModSettings.MoraleChangeWhenCaptainHeroKillsCaptainHero,
        (BattleRole.Captain, BattleRole.General) => ModSettings.MoraleChangeWhenCaptainHeroKillsGeneralHero,
        (BattleRole.General, BattleRole.UnassignedHero) => ModSettings.MoraleChangeWhenGeneralHeroKillsUnassignedHero,
        (BattleRole.General, BattleRole.Captain) => ModSettings.MoraleChangeWhenGeneralHeroKillsCaptainHero,
        (BattleRole.General, BattleRole.General) => ModSettings.MoraleChangeWhenGeneralHeroKillsGeneralHero,
        _ => 0
    };

    internal static int GetGain(BattleRole attacker, BattleRole fallen) => (attacker, fallen) switch
    {
        (BattleRole.Troop, BattleRole.UnassignedHero) => ModSettings.MoraleGainWhenTroopKillsUnassignedHero,
        (BattleRole.Troop, BattleRole.Captain) => ModSettings.MoraleGainWhenTroopKillsCaptainHero,
        (BattleRole.Troop, BattleRole.General) => ModSettings.MoraleGainWhenTroopKillsGeneralHero,
        (BattleRole.UnassignedHero, BattleRole.UnassignedHero) => ModSettings.MoraleGainWhenUnassignedHeroKillsUnassignedHero,
        (BattleRole.UnassignedHero, BattleRole.Captain) => ModSettings.MoraleGainWhenUnassignedHeroKillsCaptainHero,
        (BattleRole.UnassignedHero, BattleRole.General) => ModSettings.MoraleGainWhenUnassignedHeroKillsGeneralHero,
        (BattleRole.Captain, BattleRole.UnassignedHero) => ModSettings.MoraleGainWhenCaptainHeroKillsUnassignedHero,
        (BattleRole.Captain, BattleRole.Captain) => ModSettings.MoraleGainWhenCaptainHeroKillsCaptainHero,
        (BattleRole.Captain, BattleRole.General) => ModSettings.MoraleGainWhenCaptainHeroKillsGeneralHero,
        (BattleRole.General, BattleRole.UnassignedHero) => ModSettings.MoraleGainWhenGeneralHeroKillsUnassignedHero,
        (BattleRole.General, BattleRole.Captain) => ModSettings.MoraleGainWhenGeneralHeroKillsCaptainHero,
        (BattleRole.General, BattleRole.General) => ModSettings.MoraleGainWhenGeneralHeroKillsGeneralHero,
        _ => 0
    };

    // Only a captain or a general who strikes shakes more than the troops near the fallen one.
    internal static MoraleReach GetLossReach(BattleRole attacker, BattleRole fallen)
    {
        if (attacker is BattleRole.Troop or BattleRole.UnassignedHero)
            return MoraleReach.Range;

        return fallen switch
        {
            BattleRole.General => MoraleReach.Team,
            BattleRole.Captain => MoraleReach.CaptainFormations,
            _ => MoraleReach.Range
        };
    }

    // The same troops cheer.
    internal static MoraleReach GetGainReach(BattleRole attacker) => attacker switch
    {
        BattleRole.General => MoraleReach.Team,
        BattleRole.Captain => MoraleReach.CaptainFormations,
        _ => MoraleReach.Range
    };

    internal static float GetRange(BattleRole attacker, BattleRole fallen) => GetFallRange(fallen) + GetAttackerExtraRange(attacker);

    private static float GetFallRange(BattleRole fallen) => fallen switch
    {
        BattleRole.General => Balance.GeneralFallRange,
        BattleRole.Captain => Balance.CaptainFallRange,
        _ => Balance.UnassignedHeroFallRange
    };

    private static float GetAttackerExtraRange(BattleRole attacker) => attacker switch
    {
        BattleRole.General => Balance.GeneralAttackerExtraRange,
        BattleRole.Captain => Balance.CaptainAttackerExtraRange,
        BattleRole.UnassignedHero => Balance.UnassignedHeroAttackerExtraRange,
        _ => 0f
    };
}
