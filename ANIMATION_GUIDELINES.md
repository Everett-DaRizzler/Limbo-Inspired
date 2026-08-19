# Animation Guidelines

## Player feel

The player should feel light enough to respond immediately but heavy enough to carry momentum. Input changes velocity through acceleration and deceleration instead of teleporting between speeds. Jumps have a clear takeoff, rising phase, apex, falling phase, and landing response.

## Required principles

- Idle: quiet breathing and tiny secondary motion; never perfectly frozen.
- Start/stop: anticipation and follow-through should make acceleration visible.
- Turn: rotate the silhouette and settle rather than snapping with no weight.
- Run: use a restrained body bob and leg cadence; the silhouette stays readable.
- Jump: stretch slightly on takeoff, compress on landing, and keep airborne motion distinct from ground motion.
- Hard landing: brief squash, downward impact, and recovery before returning to locomotion.
- Air control: responsive but weaker than ground control so movement retains physicality.
- Interaction: future climbing, hanging, pushing, and pulling states should use clear full-body poses rather than only changing a label.
- Death/recovery: communicate cause and state clearly; avoid instant unexplained resets.

## Transition standard

Prefer continuous pose changes and parameter-driven motion over abrupt state swaps. Every visible change should answer what the player is doing, where their momentum is going, and whether they are grounded, airborne, or in danger.

## Current slice

The initial vertical slice uses procedural silhouette animation so the motion can be tuned before final art assets exist. Its controller exposes the same phases—idle, locomotion, takeoff, rising, falling, landing, and hard landing—and leaves room for authored sprite animation later.
