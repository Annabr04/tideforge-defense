# TideForge Defense – Game Design Document

## Overview

TideForge Defense is a city/tower defense game for Android. Players organize raw data into modular building blocks and construct coastal structures that must withstand successive ocean waves representing unorganized data and entropy.

The game is built in Unity, the dominant engine for Android mobile games.

## Theme

Order versus entropy. Coastal cities are built from carefully categorized data. The ocean continuously delivers chaos in the form of waves. Successful defense requires both structural integrity and containment systems.

## Systems

### Data Organization
Raw packets arrive. Player assigns each to a BlockType. Correct assignment contributes full integrity value. Incorrect assignment contributes reduced value or risk of later corruption.

### Structure Building
Grid-based placement. Blocks form towers, walls, and platforms. Structures have integrity values derived from the quality and quantity of organized blocks used.

### Wave Cycle
- Regular tides (light damage)
- Huge wave
- Light Phase (construction and repair window)
- Massive Final Wave (high damage; incomplete or unsteady structures collapse)

### Containment – Anchor Lattice Rule
Four or more Boolean Anchor blocks forming a closed circuit create a Containment Field.  
Effects:
- Structures inside the field take 50% less damage.
- Partial collapses are prevented while the lattice remains intact.

### Obstacles
| Obstacle       | Effect                          | Resolution Rule                          |
|----------------|---------------------------------|------------------------------------------|
| Data Corruption| Unstable blocks reduce integrity| Reorganize with adjacent matching type   |
| Entropy Surge  | Ignores normal containment      | Dual-layer walls or Light Phase Seal     |
| Tidal Rip      | Pulls structures seaward        | Place Deep Anchor blocks at bases        |

## Worlds

1. **Shallow Bay** – Tutorial world. Basic types, mild waves.
2. **Coral Reef Archive** – Intermediate. Nested data, first obstacles.
3. **Abyssal Depths** – Advanced. Hierarchical data, severe waves and surges.

## Art Direction

Original pixel-art style assets generated specifically for this project:
- Stylized ocean waves
- Modular data-block towers
- Glowing data cubes
- Coastal bay backgrounds

All art is original to TideForge Defense.

## Future Expansion

- Full grid adjacency system for accurate lattice detection
- Visual structure assembly from blocks
- Procedural data packet generation
- More worlds and obstacle types
- Save/load and progression
