using UnityEngine;

public class PlayerMetrics : MonoBehaviour {
    public DifficultyScaler scaler;
    private int playerDeaths = 0;
    private int enemyDeaths = 0;

    public void OnPlayerDeath() {
        playerDeaths++;
        UpdateScaler();
    }

    public void OnEnemyDeath() {
        enemyDeaths++;
        UpdateScaler();
    }

    private void UpdateScaler() {
        if (!scaler) return;
        float total = Mathf.Max(1, playerDeaths + enemyDeaths);
        scaler.playerWinRate = enemyDeaths / total;
        scaler.SpeedMultiplier = Mathf.Lerp(0.8f, 2.0f, scaler.playerWinRate);
        scaler.AttackRateMultiplier = Mathf.Lerp(0.8f, 2.0f, scaler.playerWinRate);
    }
}
