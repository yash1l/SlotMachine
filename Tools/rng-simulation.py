import random
from collections import Counter

# Mirrors GameConfig weights and payout evaluation for a reproducible large run.
SYMBOLS = [("Wild", 2, 50), ("Seven", 2, 20), ("Bar", 3, 12),
           ("Bell", 4, 10), ("Cherry", 7, 2), ("Free", 2, 0)]
WEIGHTS = [weight for _, weight, _ in SYMBOLS]
N = 1_000_000
rng = random.Random(20261222)
staked = paid = free_awards = wins = 0
for _ in range(N):
    line = rng.choices([s[0] for s in SYMBOLS], weights=WEIGHTS, k=3)
    staked += 50
    non_wild = [s for s in line if s not in ("Wild", "Free")]
    if "Free" not in line and len(set(non_wild)) <= 1:
        pay_symbol = non_wild[0] if non_wild else "Wild"
        multiplier = next(p for name, _, p in SYMBOLS if name == pay_symbol)
        paid += 50 * multiplier
        wins += 1
    if line.count("Free") >= 2:
        free_awards += 5
print(f"spins={N:,} wins={wins:,} win_rate={wins/N:.4%} theoretical_return={paid/staked:.4%} free_spins_awarded={free_awards:,}")
