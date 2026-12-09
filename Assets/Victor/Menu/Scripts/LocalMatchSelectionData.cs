using UnityEngine;

public static class LocalMatchSelectionData
{
    public static GameObject Player1Prefab { get; set; }
    public static GameObject Player2Prefab { get; set; }
    public static bool Player1Confirmed { get; set; }
    public static bool Player2Confirmed { get; set; }

    public static bool BothConfirmed =>
        Player1Confirmed && Player2Confirmed &&
        Player1Prefab != null && Player2Prefab != null;

    public static void ResetSelection()
    {
        Player1Confirmed = false;
        Player2Confirmed = false;
    }
}