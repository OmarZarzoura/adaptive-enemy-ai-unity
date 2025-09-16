using UnityEngine;

[CreateAssetMenu(menuName="Game/DifficultyScaler")]
public class DifficultyScaler : ScriptableObject {
    [Range(0.5f, 3f)] public float SpeedMultiplier = 1.0f;
    [Range(0.5f, 3f)] public float AttackRateMultiplier = 1.0f;
    [Range(0f, 1f)] public float FleeThreshold = 0.15f; // enemy flees if health% below this

    // Placeholder for learned signals (update from PlayerMetrics at runtime)
    public float playerWinRate = 0.5f;

    public bool ShouldFlee() {
        // Simplified heuristic connected to playerWinRate
        return playerWinRate > 0.8f && Random.value < FleeThreshold;
    }
}
