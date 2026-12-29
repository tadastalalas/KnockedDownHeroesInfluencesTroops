using KnockedDownHeroesInfluencesTroops.Core;
using KnockedDownHeroesInfluencesTroops.Data;

namespace KnockedDownHeroesInfluencesTroops.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool EnableThisModification() => MCMSettings.Instance?.EnableThisModification ?? ModConfiguration.EnableThisModificationDefault;

    internal override bool ShowOnScreenNotifications() => MCMSettings.Instance?.ShowOnScreenNotifications ?? ModConfiguration.ShowOnScreenNotificationsDefault;

    internal override bool HideUnassignedHeroNotifications() => MCMSettings.Instance?.HideUnassignedHeroNotifications ?? ModConfiguration.HideUnassignedHeroNotificationsDefault;

    internal override bool DisableKnockdownSounds() => MCMSettings.Instance?.DisableKnockdownSounds ?? ModConfiguration.DisableKnockdownSoundsDefault;

    internal override bool PlayHeroFallReactionVoiceLines() => MCMSettings.Instance?.PlayHeroFallReactionVoiceLines ?? ModConfiguration.PlayHeroFallReactionVoiceLinesDefault;

    internal override bool CountTroopCaptains() => MCMSettings.Instance?.CountTroopCaptains ?? ModConfiguration.CountTroopCaptainsDefault;

    internal override int MoraleChangeWhenTroopKillsUnassignedHero() => MCMSettings.Instance?.MoraleChangeWhenTroopKillsUnassignedHero ?? ModConfiguration.MoraleChangeWhenTroopKillsUnassignedHeroDefault;

    internal override int MoraleChangeWhenTroopKillsCaptainHero() => MCMSettings.Instance?.MoraleChangeWhenTroopKillsCaptainHero ?? ModConfiguration.MoraleChangeWhenTroopKillsCaptainHeroDefault;

    internal override int MoraleChangeWhenTroopKillsGeneralHero() => MCMSettings.Instance?.MoraleChangeWhenTroopKillsGeneralHero ?? ModConfiguration.MoraleChangeWhenTroopKillsGeneralHeroDefault;

    internal override int MoraleChangeWhenUnassignedHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleChangeWhenUnassignedHeroKillsUnassignedHero ?? ModConfiguration.MoraleChangeWhenUnassignedHeroKillsUnassignedHeroDefault;

    internal override int MoraleChangeWhenUnassignedHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleChangeWhenUnassignedHeroKillsCaptainHero ?? ModConfiguration.MoraleChangeWhenUnassignedHeroKillsCaptainHeroDefault;

    internal override int MoraleChangeWhenUnassignedHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleChangeWhenUnassignedHeroKillsGeneralHero ?? ModConfiguration.MoraleChangeWhenUnassignedHeroKillsGeneralHeroDefault;

    internal override int MoraleChangeWhenCaptainHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleChangeWhenCaptainHeroKillsUnassignedHero ?? ModConfiguration.MoraleChangeWhenCaptainHeroKillsUnassignedHeroDefault;

    internal override int MoraleChangeWhenCaptainHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleChangeWhenCaptainHeroKillsCaptainHero ?? ModConfiguration.MoraleChangeWhenCaptainHeroKillsCaptainHeroDefault;

    internal override int MoraleChangeWhenCaptainHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleChangeWhenCaptainHeroKillsGeneralHero ?? ModConfiguration.MoraleChangeWhenCaptainHeroKillsGeneralHeroDefault;

    internal override int MoraleChangeWhenGeneralHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleChangeWhenGeneralHeroKillsUnassignedHero ?? ModConfiguration.MoraleChangeWhenGeneralHeroKillsUnassignedHeroDefault;

    internal override int MoraleChangeWhenGeneralHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleChangeWhenGeneralHeroKillsCaptainHero ?? ModConfiguration.MoraleChangeWhenGeneralHeroKillsCaptainHeroDefault;

    internal override int MoraleChangeWhenGeneralHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleChangeWhenGeneralHeroKillsGeneralHero ?? ModConfiguration.MoraleChangeWhenGeneralHeroKillsGeneralHeroDefault;

    internal override int MoraleGainWhenTroopKillsUnassignedHero() => MCMSettings.Instance?.MoraleGainWhenTroopKillsUnassignedHero ?? ModConfiguration.MoraleGainWhenTroopKillsUnassignedHeroDefault;

    internal override int MoraleGainWhenTroopKillsCaptainHero() => MCMSettings.Instance?.MoraleGainWhenTroopKillsCaptainHero ?? ModConfiguration.MoraleGainWhenTroopKillsCaptainHeroDefault;

    internal override int MoraleGainWhenTroopKillsGeneralHero() => MCMSettings.Instance?.MoraleGainWhenTroopKillsGeneralHero ?? ModConfiguration.MoraleGainWhenTroopKillsGeneralHeroDefault;

    internal override int MoraleGainWhenUnassignedHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleGainWhenUnassignedHeroKillsUnassignedHero ?? ModConfiguration.MoraleGainWhenUnassignedHeroKillsUnassignedHeroDefault;

    internal override int MoraleGainWhenUnassignedHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleGainWhenUnassignedHeroKillsCaptainHero ?? ModConfiguration.MoraleGainWhenUnassignedHeroKillsCaptainHeroDefault;

    internal override int MoraleGainWhenUnassignedHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleGainWhenUnassignedHeroKillsGeneralHero ?? ModConfiguration.MoraleGainWhenUnassignedHeroKillsGeneralHeroDefault;

    internal override int MoraleGainWhenCaptainHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleGainWhenCaptainHeroKillsUnassignedHero ?? ModConfiguration.MoraleGainWhenCaptainHeroKillsUnassignedHeroDefault;

    internal override int MoraleGainWhenCaptainHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleGainWhenCaptainHeroKillsCaptainHero ?? ModConfiguration.MoraleGainWhenCaptainHeroKillsCaptainHeroDefault;

    internal override int MoraleGainWhenCaptainHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleGainWhenCaptainHeroKillsGeneralHero ?? ModConfiguration.MoraleGainWhenCaptainHeroKillsGeneralHeroDefault;

    internal override int MoraleGainWhenGeneralHeroKillsUnassignedHero() => MCMSettings.Instance?.MoraleGainWhenGeneralHeroKillsUnassignedHero ?? ModConfiguration.MoraleGainWhenGeneralHeroKillsUnassignedHeroDefault;

    internal override int MoraleGainWhenGeneralHeroKillsCaptainHero() => MCMSettings.Instance?.MoraleGainWhenGeneralHeroKillsCaptainHero ?? ModConfiguration.MoraleGainWhenGeneralHeroKillsCaptainHeroDefault;

    internal override int MoraleGainWhenGeneralHeroKillsGeneralHero() => MCMSettings.Instance?.MoraleGainWhenGeneralHeroKillsGeneralHero ?? ModConfiguration.MoraleGainWhenGeneralHeroKillsGeneralHeroDefault;

    internal override string FriendlyGeneralFallenNotification() => MCMSettings.Instance?.friendlyGeneralFallenNotification ?? ModConfiguration.FriendlyGeneralFallenNotificationDefault;

    internal override string EnemyGeneralFallenNotification() => MCMSettings.Instance?.enemyGeneralFallenNotification ?? ModConfiguration.EnemyGeneralFallenNotificationDefault;

    internal override string FriendlyInfantryCaptainFallenNotification() => MCMSettings.Instance?.friendlyInfantryCaptainFallenNotification ?? ModConfiguration.FriendlyInfantryCaptainFallenNotificationDefault;

    internal override string FriendlyRangedCaptainFallenNotification() => MCMSettings.Instance?.friendlyRangedCaptainFallenNotification ?? ModConfiguration.FriendlyRangedCaptainFallenNotificationDefault;

    internal override string FriendlyCavalryCaptainFallenNotification() => MCMSettings.Instance?.friendlyCavalryCaptainFallenNotification ?? ModConfiguration.FriendlyCavalryCaptainFallenNotificationDefault;

    internal override string FriendlyHorseArchersCaptainFallenNotification() => MCMSettings.Instance?.friendlyHorseArchersCaptainFallenNotification ?? ModConfiguration.FriendlyHorseArchersCaptainFallenNotificationDefault;

    internal override string EnemyInfantryCaptainFallenNotification() => MCMSettings.Instance?.enemyInfantryCaptainFallenNotification ?? ModConfiguration.EnemyInfantryCaptainFallenNotificationDefault;

    internal override string EnemyRangedCaptainFallenNotification() => MCMSettings.Instance?.enemyRangedCaptainFallenNotification ?? ModConfiguration.EnemyRangedCaptainFallenNotificationDefault;

    internal override string EnemyCavalryCaptainFallenNotification() => MCMSettings.Instance?.enemyCavalryCaptainFallenNotification ?? ModConfiguration.EnemyCavalryCaptainFallenNotificationDefault;

    internal override string EnemyHorseArchersCaptainFallenNotification() => MCMSettings.Instance?.enemyHorseArchersCaptainFallenNotification ?? ModConfiguration.EnemyHorseArchersCaptainFallenNotificationDefault;

    internal override string FriendlyUnassignedHeroFallenNotification() => MCMSettings.Instance?.friendlyUnassignedHeroFallenNotification ?? ModConfiguration.FriendlyUnassignedHeroFallenNotificationDefault;

    internal override string EnemyUnassignedHeroFallenNotification() => MCMSettings.Instance?.enemyUnassignedHeroFallenNotification ?? ModConfiguration.EnemyUnassignedHeroFallenNotificationDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
