# KnockedDownHeroesInfluencesTroops — Features

| Feature | Gate | File |
|---|---|---|
| Hero or formation captain knocked down in a field, siege or sally-out battle: losing side loses morale, attacking side gains morale; how far it reaches depends on who strikes (troop / unassigned hero → range, captain → formation, general → team) | setting:EnableThisModification (+ 12 penalty and 12 gain settings) | `Missions\KnockedDownHeroesInfluencesTroopsMissionBehavior.cs`, `Missions\MoraleRules.cs`, `Missions\BattleRole.cs`, `Missions\MoraleReach.cs`, `Core\Balance.cs`, `SubModule.cs` |
| Ordinary troops who lead a formation count as formation captains | setting:CountTroopCaptains | `Missions\KnockedDownHeroesInfluencesTroopsMissionBehavior.cs` |
| Attacker's troops cheer (the ones who gain morale), spread over frames | setting:EnableThisModification | `Missions\MissionUtilities.cs`, `Core\Balance.cs` |
| On-screen notification with sound when a hero or captain falls | setting:ShowOnScreenNotifications, HideUnassignedHeroNotifications, DisableKnockdownSounds | `Missions\MissionUtilities.cs`, `Missions\FormationKind.cs` |
| Editable notification texts; defaults shown translated | setting:12 notification texts | `Missions\MissionUtilities.cs`, `Data\ModConfiguration.cs`, `Core\Texts.cs` |
| Player's voice line when a friendly general or captain falls | setting:PlayHeroFallReactionVoiceLines | `Missions\MissionUtilities.cs`, `_Module\ModuleData\module_sounds.xml`, `_Module\ModuleSounds\` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\KdhitLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
