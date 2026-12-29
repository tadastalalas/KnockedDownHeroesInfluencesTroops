using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using KnockedDownHeroesInfluencesTroops.Data;
using KnockedDownHeroesInfluencesTroops.Diagnostics;

namespace KnockedDownHeroesInfluencesTroops.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    #region Main settings
    internal static bool EnableThisModification => _mcm != null ? _mcm.EnableThisModification() : _xml.MainSettings.EnableThisModification;

    internal static bool ShowOnScreenNotifications => _mcm != null ? _mcm.ShowOnScreenNotifications() : _xml.MainSettings.ShowOnScreenNotifications;

    internal static bool HideUnassignedHeroNotifications => _mcm != null ? _mcm.HideUnassignedHeroNotifications() : _xml.MainSettings.HideUnassignedHeroNotifications;

    internal static bool DisableKnockdownSounds => _mcm != null ? _mcm.DisableKnockdownSounds() : _xml.MainSettings.DisableKnockdownSounds;

    internal static bool PlayHeroFallReactionVoiceLines => _mcm != null ? _mcm.PlayHeroFallReactionVoiceLines() : _xml.MainSettings.PlayHeroFallReactionVoiceLines;

    internal static bool CountTroopCaptains => _mcm != null ? _mcm.CountTroopCaptains() : _xml.MainSettings.CountTroopCaptains;
    #endregion

    #region Morale penalties
    internal static int MoraleChangeWhenTroopKillsUnassignedHero => _mcm != null ? _mcm.MoraleChangeWhenTroopKillsUnassignedHero() : _xml.MoralePenalties.MoraleChangeWhenTroopKillsUnassignedHero;

    internal static int MoraleChangeWhenTroopKillsCaptainHero => _mcm != null ? _mcm.MoraleChangeWhenTroopKillsCaptainHero() : _xml.MoralePenalties.MoraleChangeWhenTroopKillsCaptainHero;

    internal static int MoraleChangeWhenTroopKillsGeneralHero => _mcm != null ? _mcm.MoraleChangeWhenTroopKillsGeneralHero() : _xml.MoralePenalties.MoraleChangeWhenTroopKillsGeneralHero;

    internal static int MoraleChangeWhenUnassignedHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleChangeWhenUnassignedHeroKillsUnassignedHero() : _xml.MoralePenalties.MoraleChangeWhenUnassignedHeroKillsUnassignedHero;

    internal static int MoraleChangeWhenUnassignedHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleChangeWhenUnassignedHeroKillsCaptainHero() : _xml.MoralePenalties.MoraleChangeWhenUnassignedHeroKillsCaptainHero;

    internal static int MoraleChangeWhenUnassignedHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleChangeWhenUnassignedHeroKillsGeneralHero() : _xml.MoralePenalties.MoraleChangeWhenUnassignedHeroKillsGeneralHero;

    internal static int MoraleChangeWhenCaptainHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleChangeWhenCaptainHeroKillsUnassignedHero() : _xml.MoralePenalties.MoraleChangeWhenCaptainHeroKillsUnassignedHero;

    internal static int MoraleChangeWhenCaptainHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleChangeWhenCaptainHeroKillsCaptainHero() : _xml.MoralePenalties.MoraleChangeWhenCaptainHeroKillsCaptainHero;

    internal static int MoraleChangeWhenCaptainHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleChangeWhenCaptainHeroKillsGeneralHero() : _xml.MoralePenalties.MoraleChangeWhenCaptainHeroKillsGeneralHero;

    internal static int MoraleChangeWhenGeneralHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleChangeWhenGeneralHeroKillsUnassignedHero() : _xml.MoralePenalties.MoraleChangeWhenGeneralHeroKillsUnassignedHero;

    internal static int MoraleChangeWhenGeneralHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleChangeWhenGeneralHeroKillsCaptainHero() : _xml.MoralePenalties.MoraleChangeWhenGeneralHeroKillsCaptainHero;

    internal static int MoraleChangeWhenGeneralHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleChangeWhenGeneralHeroKillsGeneralHero() : _xml.MoralePenalties.MoraleChangeWhenGeneralHeroKillsGeneralHero;
    #endregion

    #region Morale gains
    internal static int MoraleGainWhenTroopKillsUnassignedHero => _mcm != null ? _mcm.MoraleGainWhenTroopKillsUnassignedHero() : _xml.MoraleGains.MoraleGainWhenTroopKillsUnassignedHero;

    internal static int MoraleGainWhenTroopKillsCaptainHero => _mcm != null ? _mcm.MoraleGainWhenTroopKillsCaptainHero() : _xml.MoraleGains.MoraleGainWhenTroopKillsCaptainHero;

    internal static int MoraleGainWhenTroopKillsGeneralHero => _mcm != null ? _mcm.MoraleGainWhenTroopKillsGeneralHero() : _xml.MoraleGains.MoraleGainWhenTroopKillsGeneralHero;

    internal static int MoraleGainWhenUnassignedHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleGainWhenUnassignedHeroKillsUnassignedHero() : _xml.MoraleGains.MoraleGainWhenUnassignedHeroKillsUnassignedHero;

    internal static int MoraleGainWhenUnassignedHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleGainWhenUnassignedHeroKillsCaptainHero() : _xml.MoraleGains.MoraleGainWhenUnassignedHeroKillsCaptainHero;

    internal static int MoraleGainWhenUnassignedHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleGainWhenUnassignedHeroKillsGeneralHero() : _xml.MoraleGains.MoraleGainWhenUnassignedHeroKillsGeneralHero;

    internal static int MoraleGainWhenCaptainHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleGainWhenCaptainHeroKillsUnassignedHero() : _xml.MoraleGains.MoraleGainWhenCaptainHeroKillsUnassignedHero;

    internal static int MoraleGainWhenCaptainHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleGainWhenCaptainHeroKillsCaptainHero() : _xml.MoraleGains.MoraleGainWhenCaptainHeroKillsCaptainHero;

    internal static int MoraleGainWhenCaptainHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleGainWhenCaptainHeroKillsGeneralHero() : _xml.MoraleGains.MoraleGainWhenCaptainHeroKillsGeneralHero;

    internal static int MoraleGainWhenGeneralHeroKillsUnassignedHero => _mcm != null ? _mcm.MoraleGainWhenGeneralHeroKillsUnassignedHero() : _xml.MoraleGains.MoraleGainWhenGeneralHeroKillsUnassignedHero;

    internal static int MoraleGainWhenGeneralHeroKillsCaptainHero => _mcm != null ? _mcm.MoraleGainWhenGeneralHeroKillsCaptainHero() : _xml.MoraleGains.MoraleGainWhenGeneralHeroKillsCaptainHero;

    internal static int MoraleGainWhenGeneralHeroKillsGeneralHero => _mcm != null ? _mcm.MoraleGainWhenGeneralHeroKillsGeneralHero() : _xml.MoraleGains.MoraleGainWhenGeneralHeroKillsGeneralHero;
    #endregion

    #region Notification texts
    internal static string FriendlyGeneralFallenNotification => _mcm != null ? _mcm.FriendlyGeneralFallenNotification() : _xml.NotificationTexts.FriendlyGeneralFallenNotification;

    internal static string EnemyGeneralFallenNotification => _mcm != null ? _mcm.EnemyGeneralFallenNotification() : _xml.NotificationTexts.EnemyGeneralFallenNotification;

    internal static string FriendlyInfantryCaptainFallenNotification => _mcm != null ? _mcm.FriendlyInfantryCaptainFallenNotification() : _xml.NotificationTexts.FriendlyInfantryCaptainFallenNotification;

    internal static string FriendlyRangedCaptainFallenNotification => _mcm != null ? _mcm.FriendlyRangedCaptainFallenNotification() : _xml.NotificationTexts.FriendlyRangedCaptainFallenNotification;

    internal static string FriendlyCavalryCaptainFallenNotification => _mcm != null ? _mcm.FriendlyCavalryCaptainFallenNotification() : _xml.NotificationTexts.FriendlyCavalryCaptainFallenNotification;

    internal static string FriendlyHorseArchersCaptainFallenNotification => _mcm != null ? _mcm.FriendlyHorseArchersCaptainFallenNotification() : _xml.NotificationTexts.FriendlyHorseArchersCaptainFallenNotification;

    internal static string EnemyInfantryCaptainFallenNotification => _mcm != null ? _mcm.EnemyInfantryCaptainFallenNotification() : _xml.NotificationTexts.EnemyInfantryCaptainFallenNotification;

    internal static string EnemyRangedCaptainFallenNotification => _mcm != null ? _mcm.EnemyRangedCaptainFallenNotification() : _xml.NotificationTexts.EnemyRangedCaptainFallenNotification;

    internal static string EnemyCavalryCaptainFallenNotification => _mcm != null ? _mcm.EnemyCavalryCaptainFallenNotification() : _xml.NotificationTexts.EnemyCavalryCaptainFallenNotification;

    internal static string EnemyHorseArchersCaptainFallenNotification => _mcm != null ? _mcm.EnemyHorseArchersCaptainFallenNotification() : _xml.NotificationTexts.EnemyHorseArchersCaptainFallenNotification;

    internal static string FriendlyUnassignedHeroFallenNotification => _mcm != null ? _mcm.FriendlyUnassignedHeroFallenNotification() : _xml.NotificationTexts.FriendlyUnassignedHeroFallenNotification;

    internal static string EnemyUnassignedHeroFallenNotification => _mcm != null ? _mcm.EnemyUnassignedHeroFallenNotification() : _xml.NotificationTexts.EnemyUnassignedHeroFallenNotification;
    #endregion

    #region Technical settings
    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;
    #endregion

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start (campaign or custom battle).
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            KdhitLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    #region MCM reads
    #endregion

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            KdhitLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                KdhitLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            KdhitLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            KdhitLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            KdhitLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
