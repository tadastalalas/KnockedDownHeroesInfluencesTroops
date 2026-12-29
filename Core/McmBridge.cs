using System;
using System.IO;
using System.Reflection;
using KnockedDownHeroesInfluencesTroops.Data;
using KnockedDownHeroesInfluencesTroops.Diagnostics;
using TaleWorlds.ModuleManager;

namespace KnockedDownHeroesInfluencesTroops.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in KnockedDownHeroesInfluencesTroops.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "KnockedDownHeroesInfluencesTroops.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract bool EnableThisModification();

    internal abstract bool ShowOnScreenNotifications();

    internal abstract bool HideUnassignedHeroNotifications();

    internal abstract bool DisableKnockdownSounds();

    internal abstract bool PlayHeroFallReactionVoiceLines();

    internal abstract bool CountTroopCaptains();

    internal abstract int MoraleChangeWhenTroopKillsUnassignedHero();

    internal abstract int MoraleChangeWhenTroopKillsCaptainHero();

    internal abstract int MoraleChangeWhenTroopKillsGeneralHero();

    internal abstract int MoraleChangeWhenUnassignedHeroKillsUnassignedHero();

    internal abstract int MoraleChangeWhenUnassignedHeroKillsCaptainHero();

    internal abstract int MoraleChangeWhenUnassignedHeroKillsGeneralHero();

    internal abstract int MoraleChangeWhenCaptainHeroKillsUnassignedHero();

    internal abstract int MoraleChangeWhenCaptainHeroKillsCaptainHero();

    internal abstract int MoraleChangeWhenCaptainHeroKillsGeneralHero();

    internal abstract int MoraleChangeWhenGeneralHeroKillsUnassignedHero();

    internal abstract int MoraleChangeWhenGeneralHeroKillsCaptainHero();

    internal abstract int MoraleChangeWhenGeneralHeroKillsGeneralHero();

    internal abstract int MoraleGainWhenTroopKillsUnassignedHero();

    internal abstract int MoraleGainWhenTroopKillsCaptainHero();

    internal abstract int MoraleGainWhenTroopKillsGeneralHero();

    internal abstract int MoraleGainWhenUnassignedHeroKillsUnassignedHero();

    internal abstract int MoraleGainWhenUnassignedHeroKillsCaptainHero();

    internal abstract int MoraleGainWhenUnassignedHeroKillsGeneralHero();

    internal abstract int MoraleGainWhenCaptainHeroKillsUnassignedHero();

    internal abstract int MoraleGainWhenCaptainHeroKillsCaptainHero();

    internal abstract int MoraleGainWhenCaptainHeroKillsGeneralHero();

    internal abstract int MoraleGainWhenGeneralHeroKillsUnassignedHero();

    internal abstract int MoraleGainWhenGeneralHeroKillsCaptainHero();

    internal abstract int MoraleGainWhenGeneralHeroKillsGeneralHero();

    internal abstract string FriendlyGeneralFallenNotification();

    internal abstract string EnemyGeneralFallenNotification();

    internal abstract string FriendlyInfantryCaptainFallenNotification();

    internal abstract string FriendlyRangedCaptainFallenNotification();

    internal abstract string FriendlyCavalryCaptainFallenNotification();

    internal abstract string FriendlyHorseArchersCaptainFallenNotification();

    internal abstract string EnemyInfantryCaptainFallenNotification();

    internal abstract string EnemyRangedCaptainFallenNotification();

    internal abstract string EnemyCavalryCaptainFallenNotification();

    internal abstract string EnemyHorseArchersCaptainFallenNotification();

    internal abstract string FriendlyUnassignedHeroFallenNotification();

    internal abstract string EnemyUnassignedHeroFallenNotification();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            KdhitLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
