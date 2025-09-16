# Adaptive Enemy AI in Unity

**Pitch:** Enemies adapt to the player's behavior (difficulty scaling with simple RL-style update rules).  
**Stack:** Unity (C#) for gameplay + optional Python notebooks for experimentation.

## Highlights
- Modular **EnemyAI** with finite state machine (Idle/Chase/Attack/Flee).
- **DifficultyScaler** learns from player performance (deaths, damage ratios).
- **ScriptableObject**-based balancing for tunable parameters.
- Ready-to-extend CI (placeholder) and docs.

## Structure
```
Assets/
  Scripts/
    EnemyAI.cs
    DifficultyScaler.cs
    PlayerMetrics.cs
  ScriptableObjects/
Docs/
  design.md
python/
  notebooks/
    training_ideas.ipynb
.github/workflows/
  unity-ci.yml
LICENSE
```

## Getting Started
1. Open in Unity 2022+.
2. Add `EnemyAI` to enemy prefab, assign references to `Player` transform and `DifficultyScaler` asset.
3. Press Play. Tweak ScriptableObject values to observe behavior changes.

## Why it’s impressive
- Shows **gameplay engineering** + **adaptive behavior** concepts.
- Clean, testable scripts with clear responsibilities.
- Space for ML/RL integration via Python notebooks.

---

### Roadmap
- [ ] Add decision utility curves
- [ ] Integrate ML-Agents or custom inference server
- [ ] Add unit tests (Unity Test Framework)
- [ ] CI: build Windows/Linux player
