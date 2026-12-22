using System.Collections.Generic;
using KnockedDownHeroesInfluencesTroops.Core;
using KnockedDownHeroesInfluencesTroops.Data;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace KnockedDownHeroesInfluencesTroops.Missions;

internal static class MissionUtilities
{
    private static readonly Queue<Agent> CheerQueue = new();
    private static float _cheerBatchTimer;
    private static bool _cheeringInProgress;

    private const string GeneralFallReactionSoundMale = "kdhit_general_fall_reaction_male";
    private const string GeneralFallReactionSoundFemale = "kdhit_general_fall_reaction_female";
    private const string CaptainFallReactionSoundMale = "kdhit_captain_fall_reaction_male";
    private const string CaptainFallReactionSoundFemale = "kdhit_captain_fall_reaction_female";

    private static readonly Dictionary<string, int> FallReactionSoundIdCache = new();

    private const string SoundFriendlyFalls = "event:/ui/notification/death";
    private const string SoundEnemyFalls = "event:/ui/notification/levelup";

    private const string FriendlyLogLabel = "Friendly";
    private const string EnemyLogLabel = "Enemy";
    private const string UnknownAgentName = "Unknown";
    private const string NotHeroLogLabel = " (not a hero)";

    private static string ResolveSound(bool isFriendly) => ModSettings.DisableKnockdownSounds ? string.Empty : isFriendly ? SoundFriendlyFalls : SoundEnemyFalls;

    internal static void PlayHeroFallReactionVoiceLine(Agent victimAgent, BattleRole victimRole)
    {
        if (victimRole != BattleRole.General && victimRole != BattleRole.Captain)
            return;

        if (!ModSettings.PlayHeroFallReactionVoiceLines || Mission.Current == null)
            return;

        Agent? mainAgent = Agent.Main;
        if (mainAgent?.Team == null || !mainAgent.IsActive() || mainAgent == victimAgent)
            return;

        if (victimAgent.Team?.Side != mainAgent.Team.Side)
            return;

        string soundName = victimRole == BattleRole.General
            ? (mainAgent.IsFemale ? GeneralFallReactionSoundFemale : GeneralFallReactionSoundMale)
            : (mainAgent.IsFemale ? CaptainFallReactionSoundFemale : CaptainFallReactionSoundMale);

        if (!FallReactionSoundIdCache.TryGetValue(soundName, out int soundId))
        {
            soundId = SoundEvent.GetEventIdFromString(soundName);
            if (soundId >= 0)
                FallReactionSoundIdCache[soundName] = soundId;
        }

        if (soundId < 0)
            return;

        Mission.Current.MakeSound(soundId, mainAgent.Position, false, true, -1, -1);
    }

    internal static void QueueCheer(List<Agent> troops)
    {
        for (int i = 0; i < troops.Count; i++)
            CheerQueue.Enqueue(troops[i]);

        _cheeringInProgress = CheerQueue.Count > 0;
    }

    internal static void ProcessCheerQueue(float dt)
    {
        if (!_cheeringInProgress)
            return;

        _cheerBatchTimer += dt;
        if (_cheerBatchTimer < Balance.CheerBatchIntervalSeconds)
            return;

        int count = 0;
        while (CheerQueue.Count > 0 && count < Balance.CheerBatchSize)
        {
            Agent agent = CheerQueue.Dequeue();
            if (!agent.IsActive())
                continue;

            agent.SetWantsToYell();
            count++;
        }

        _cheerBatchTimer = 0f;

        if (CheerQueue.Count == 0)
            _cheeringInProgress = false;
    }

    private static FormationKind GetFormationKind(Formation? formation)
    {
        if (formation == null)
            return FormationKind.Unknown;
        if (formation.QuerySystem.IsInfantryFormation)
            return FormationKind.Infantry;
        if (formation.QuerySystem.IsRangedFormation)
            return FormationKind.Archers;
        if (formation.QuerySystem.IsCavalryFormation)
            return FormationKind.Cavalry;
        if (formation.QuerySystem.IsRangedCavalryFormation)
            return FormationKind.HorseArchers;
        return FormationKind.Unknown;
    }

    // Debug only: callers check ModSettings.LoggingEnabled first.
    internal static string DescribeForLog(Agent agent, BattleRole role) =>
        $"{(agent.Team.IsPlayerAlly ? FriendlyLogLabel : EnemyLogLabel)} {role} {agent.Name ?? UnknownAgentName}{(agent.IsHero ? string.Empty : NotHeroLogLabel)}";

    internal static void ShowFallNotification(Agent attackerAgent, Agent victimAgent, BattleRole victimRole, Formation? captainedFormation)
    {
        switch (victimRole)
        {
            case BattleRole.General:
                DisplayQuickInformationMessageWhenGeneralFalls(attackerAgent, victimAgent);
                break;
            case BattleRole.Captain:
                DisplayQuickInformationMessageWhenCaptainFalls(attackerAgent, victimAgent, captainedFormation);
                break;
            case BattleRole.UnassignedHero:
                DisplayQuickInformationMessageWhenUnassignedHeroFalls(attackerAgent, victimAgent);
                break;
        }
    }

    private static void DisplayQuickInformationMessageWhenGeneralFalls(Agent attackerAgent, Agent victimAgent)
    {
        if (victimAgent.Team.IsPlayerTeam || victimAgent.Team.IsPlayerAlly)
            ShowQuickInformation(NotificationText(ModSettings.FriendlyGeneralFallenNotification, ModConfiguration.FriendlyGeneralFallenNotificationDefault, Texts.FriendlyGeneralFallen), attackerAgent, true);
        if (!victimAgent.Team.IsPlayerTeam && !victimAgent.Team.IsPlayerAlly)
            ShowQuickInformation(NotificationText(ModSettings.EnemyGeneralFallenNotification, ModConfiguration.EnemyGeneralFallenNotificationDefault, Texts.EnemyGeneralFallen), attackerAgent, false);
    }

    private static void DisplayQuickInformationMessageWhenCaptainFalls(Agent attackerAgent, Agent victimAgent, Formation? captainedFormation)
    {
        FormationKind formationKind = GetFormationKind(captainedFormation);

        if (victimAgent.Team.IsPlayerTeam || victimAgent.Team.IsPlayerAlly)
        {
            TextObject message = formationKind switch
            {
                FormationKind.Infantry => NotificationText(ModSettings.FriendlyInfantryCaptainFallenNotification, ModConfiguration.FriendlyInfantryCaptainFallenNotificationDefault, Texts.FriendlyInfantryCaptainFallen),
                FormationKind.Archers => NotificationText(ModSettings.FriendlyRangedCaptainFallenNotification, ModConfiguration.FriendlyRangedCaptainFallenNotificationDefault, Texts.FriendlyRangedCaptainFallen),
                FormationKind.Cavalry => NotificationText(ModSettings.FriendlyCavalryCaptainFallenNotification, ModConfiguration.FriendlyCavalryCaptainFallenNotificationDefault, Texts.FriendlyCavalryCaptainFallen),
                FormationKind.HorseArchers => NotificationText(ModSettings.FriendlyHorseArchersCaptainFallenNotification, ModConfiguration.FriendlyHorseArchersCaptainFallenNotificationDefault, Texts.FriendlyHorseArchersCaptainFallen),
                _ => Texts.FriendlyCaptainFallen
            };
            ShowQuickInformation(message, attackerAgent, true);
        }
        else if (!victimAgent.Team.IsPlayerTeam && !victimAgent.Team.IsPlayerAlly)
        {
            TextObject message = formationKind switch
            {
                FormationKind.Infantry => NotificationText(ModSettings.EnemyInfantryCaptainFallenNotification, ModConfiguration.EnemyInfantryCaptainFallenNotificationDefault, Texts.EnemyInfantryCaptainFallen),
                FormationKind.Archers => NotificationText(ModSettings.EnemyRangedCaptainFallenNotification, ModConfiguration.EnemyRangedCaptainFallenNotificationDefault, Texts.EnemyRangedCaptainFallen),
                FormationKind.Cavalry => NotificationText(ModSettings.EnemyCavalryCaptainFallenNotification, ModConfiguration.EnemyCavalryCaptainFallenNotificationDefault, Texts.EnemyCavalryCaptainFallen),
                FormationKind.HorseArchers => NotificationText(ModSettings.EnemyHorseArchersCaptainFallenNotification, ModConfiguration.EnemyHorseArchersCaptainFallenNotificationDefault, Texts.EnemyHorseArchersCaptainFallen),
                _ => Texts.EnemyCaptainFallen
            };
            ShowQuickInformation(message, attackerAgent, false);
        }
    }

    private static void DisplayQuickInformationMessageWhenUnassignedHeroFalls(Agent attackerAgent, Agent victimAgent)
    {
        if (ModSettings.HideUnassignedHeroNotifications)
            return;

        if (victimAgent.Team.IsPlayerTeam || victimAgent.Team.IsPlayerAlly)
            ShowQuickInformation(NotificationText(ModSettings.FriendlyUnassignedHeroFallenNotification, ModConfiguration.FriendlyUnassignedHeroFallenNotificationDefault, Texts.FriendlyUnassignedHeroFallen), attackerAgent, true);
        if (!victimAgent.Team.IsPlayerTeam && !victimAgent.Team.IsPlayerAlly)
            ShowQuickInformation(NotificationText(ModSettings.EnemyUnassignedHeroFallenNotification, ModConfiguration.EnemyUnassignedHeroFallenNotificationDefault, Texts.EnemyUnassignedHeroFallen), attackerAgent, false);
    }

    // A text still equal to its English default is shown translated; a text the player changed is shown as typed.
    private static TextObject NotificationText(string value, string englishDefault, TextObject translated) => value == englishDefault ? translated : new TextObject(value);

    private static void ShowQuickInformation(TextObject message, Agent attackerAgent, bool isFriendly) =>
        MBInformationManager.AddQuickInformation(message, Balance.NotificationDurationMs, attackerAgent.Character, null, ResolveSound(isFriendly));

    internal static void ResetCheerState()
    {
        CheerQueue.Clear();
        _cheerBatchTimer = 0f;
        _cheeringInProgress = false;
    }
}
