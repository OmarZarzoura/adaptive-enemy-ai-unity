using UnityEngine;

public class EnemyAI : MonoBehaviour {
    public Transform player;
    public float sightRange = 8f;
    public float attackRange = 1.5f;
    public float moveSpeed = 3f;

    private enum State { Idle, Chase, Attack, Flee }
    private State state = State.Idle;

    private DifficultyScaler scaler;
    private float nextDecisionTime = 0f;

    void Start() {
        scaler = FindObjectOfType<DifficultyScaler>();
        if (scaler != null) {
            moveSpeed *= scaler.SpeedMultiplier;
        }
    }

    void Update() {
        if (!player) return;

        float dist = Vector3.Distance(transform.position, player.position);
        switch (state) {
            case State.Idle:
                if (dist < sightRange) state = State.Chase;
                break;
            case State.Chase:
                transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
                if (dist <= attackRange) state = State.Attack;
                break;
            case State.Attack:
                if (Time.time >= nextDecisionTime) {
                    // Placeholder "attack" — in real project, trigger animation & damage
                    Debug.Log("Enemy attacks!");
                    nextDecisionTime = Time.time + Mathf.Max(0.2f, 1.2f / (scaler ? scaler.AttackRateMultiplier : 1f));
                }
                if (dist > attackRange * 1.2f) state = State.Chase;
                if (scaler && scaler.ShouldFlee()) state = State.Flee;
                break;
            case State.Flee:
                // Simple flee opposite direction
                Vector3 dir = (transform.position - player.position).normalized;
                transform.position += dir * moveSpeed * Time.deltaTime;
                if (dist > sightRange * 1.5f) state = State.Idle;
                break;
        }
    }
}
