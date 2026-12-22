using System.Collections.Generic;
using KnockedDownHeroesInfluencesTroops.Core;
using KnockedDownHeroesInfluencesTroops.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace KnockedDownHeroesInfluencesTroops.Missions;

// KDHIT-FEATURE: a hero or a formation captain knocked down in a field, siege or sally-out battle changes troop morale, makes the attacker's troops cheer, shows a notification and plays a voice line | gate: setting:EnableThisModification (ordinary troops as captains: setting:CountTroopCaptains)
public class KnockedDownHeroesInfluencesTroopsMissionBehavior : MissionBehavior
{
    public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

    private readonly List<Agent> _losingTroops = [];
    private readonly List<Agent> _gainingTroops = [];

    private static bool IsSupportedBattle => Mission.Current is { } mission && (mission.IsFieldBattle || mission.IsSiegeBattle || mission.IsSallyOutBattle);

    public override void OnMissionTick(float dt)
    {
        base.OnMissionTick(dt);

        if (ModSettings.EnableThisModification)
            MissionUtilities.ProcessCheerQueue(dt);
    }

    // Roles are read here, at the moment of the fall: the game clears Formation.Captain only after every behavior's OnAgentRemoved.
    public override void OnAgentRemoved(Agent? affectedAgent, Agent? affectorAgent, AgentState agentState, KillingBlow blow)
    {
        base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

        if (!ModSettings.EnableThisModification || !IsSupportedBattle)
            return;

        if (agentState != AgentState.Killed && agentState != AgentState.Unconscious)
            return;

        // Trampled: the game names the horse as the attacker, the knockdown belongs to its rider.
        Agent? attacker = affectorAgent is { IsMount: true } ? affectorAgent.RiderAgent : affectorAgent;

        if (affectedAgent is not { IsHuman: true } || attacker == null || attacker == affectedAgent ||
            affectedAgent.Team == null || attacker.Team == null || !affectedAgent.Team.IsEnemyOf(attacker.Team))
            return;

        BattleRole fallenRole = GetRole(affectedAgent, out Formation? fallenFormation);
        if (fallenRole == BattleRole.Troop)
            return;

        BattleRole attackerRole = GetRole(attacker, out _);

        ApplyMorale(attacker, attackerRole, affectedAgent, fallenRole);
        MissionUtilities.QueueCheer(_gainingTroops);
        MissionUtilities.PlayHeroFallReactionVoiceLine(affectedAgent, fallenRole);

        if (ModSettings.ShowOnScreenNotifications)
            MissionUtilities.ShowFallNotification(attacker, affectedAgent, fallenRole, fallenFormation);
    }

    private static BattleRole GetRole(Agent agent, out Formation? captainedFormation)
    {
        captainedFormation = null;

        if (agent.Team.GeneralAgent == agent)
            return BattleRole.General;

        if (agent.IsHero || ModSettings.CountTroopCaptains)
        {
            captainedFormation = GetCaptainedFormation(agent);
            if (captainedFormation != null)
                return BattleRole.Captain;
        }

        return agent.IsHero ? BattleRole.UnassignedHero : BattleRole.Troop;
    }

    private static Formation? GetCaptainedFormation(Agent agent)
    {
        if (agent.Formation is { } ownFormation && ownFormation.Captain == agent)
            return ownFormation;

        // A captain can lead a formation he does not stand in.
        MBList<Formation> formations = agent.Team.FormationsIncludingEmpty;
        for (int i = 0; i < formations.Count; i++)
        {
            Formation formation = formations[i];
            if (formation.Captain == agent && formation.CountOfUnits > 0)
                return formation;
        }

        return null;
    }

    private void ApplyMorale(Agent attacker, BattleRole attackerRole, Agent fallen, BattleRole fallenRole)
    {
        float range = MoraleRules.GetRange(attackerRole, fallenRole);
        MoraleReach lossReach = MoraleRules.GetLossReach(attackerRole, fallenRole);
        MoraleReach gainReach = MoraleRules.GetGainReach(attackerRole);
        int loss = MoraleRules.GetLoss(attackerRole, fallenRole);
        int gain = MoraleRules.GetGain(attackerRole, fallenRole);

        CollectTroops(fallen, lossReach, range, _losingTroops);
        CollectTroops(attacker, gainReach, range, _gainingTroops);
        ChangeMorale(_losingTroops, -loss);
        ChangeMorale(_gainingTroops, gain);

        if (ModSettings.LoggingEnabled)
            KdhitLog.Debug($"{MissionUtilities.DescribeForLog(attacker, attackerRole)} knocked down {MissionUtilities.DescribeForLog(fallen, fallenRole)}. " +
                           $"Loss {loss} ({lossReach}, {_losingTroops.Count} troops), gain {gain} ({gainReach}, {_gainingTroops.Count} troops), range {range} m.");
    }

    private void CollectTroops(Agent center, MoraleReach reach, float range, List<Agent> troops)
    {
        troops.Clear();

        if (reach != MoraleReach.Range)
        {
            MBReadOnlyList<Agent> teamAgents = center.Team.ActiveAgents;
            for (int i = 0; i < teamAgents.Count; i++)
            {
                Agent agent = teamAgents[i];
                if (reach == MoraleReach.Team || agent.Formation?.Captain == center)
                    troops.Add(agent);
            }

            return;
        }

        // Allied parties fight in a team of their own: a range reaches every friendly team.
        Vec3 origin = center.Position;
        float rangeSquared = range * range;
        Mission.TeamCollection teams = Mission.Teams;
        for (int t = 0; t < teams.Count; t++)
        {
            Team team = teams[t];
            if (!team.IsFriendOf(center.Team))
                continue;

            MBReadOnlyList<Agent> agents = team.ActiveAgents;
            for (int i = 0; i < agents.Count; i++)
            {
                Agent agent = agents[i];
                if (agent.Position.DistanceSquared(origin) < rangeSquared)
                    troops.Add(agent);
            }
        }
    }

    private static void ChangeMorale(List<Agent> troops, int change)
    {
        if (change == 0)
            return;

        for (int i = 0; i < troops.Count; i++)
            troops[i].ChangeMorale(change);
    }

    public override void OnRemoveBehavior()
    {
        base.OnRemoveBehavior();
        MissionUtilities.ResetCheerState();
    }
}
