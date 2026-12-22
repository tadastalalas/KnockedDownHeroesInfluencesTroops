namespace KnockedDownHeroesInfluencesTroops.Core;

// Gameplay numbers (not player settings).
internal static class Balance
{
    // Radius in metres around the fallen one (losses) or the attacker (gains, cheering), by the fallen one's role.
    internal const float UnassignedHeroFallRange = 10f;
    internal const float CaptainFallRange = 20f;
    internal const float GeneralFallRange = 30f;

    // Added to the fall range by the attacker's role (an ordinary troop adds nothing).
    internal const float UnassignedHeroAttackerExtraRange = 5f;
    internal const float CaptainAttackerExtraRange = 10f;
    internal const float GeneralAttackerExtraRange = 15f;

    // Cheering is spread over frames: this many agents yell per batch, one batch every CheerBatchIntervalSeconds.
    internal const int CheerBatchSize = 10;
    internal const float CheerBatchIntervalSeconds = 0.1f;

    // Extra time an on-screen notification stays visible.
    internal const int NotificationDurationMs = 2000;
}
