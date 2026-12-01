# TideForge Defense

Android tower defense game where players organize chaotic data into building blocks to construct coastal cities and defensive structures that withstand ocean waves.

Built with **Unity** (the most widely used engine for Android games).

## Game Concept

Players act as Data Architects protecting coastal settlements from the entropy of the ocean. Raw data streams must be organized into typed building blocks that form modular structures. These structures must survive successive waves of unorganized data (tides and huge waves). After major waves comes a Light Phase for construction and repair, followed by a massive Final Wave that can collapse incomplete or unstable structures.

### Core Loop

1. **Organize Data** – Receive raw data packets and categorize them into typed blocks (Integer Strength, String Flex, Boolean Anchor, Array Wall, etc.).
2. **Build Structures** – Place blocks on a coastal grid to form towers, walls, and containment lattices.
3. **Survive Waves** – Tides and huge waves attack from the ocean. Structures take damage based on integrity.
4. **Light Phase** – After a huge wave, daylight returns. Build, repair, and stabilize before the Final Wave.
5. **Final Wave** – If the structure is not complete and steady (integrity threshold met), it collapses.

### Containment Rule

**Anchor Lattice**: Connecting four or more Boolean Anchor blocks in a closed square or circuit creates a Containment Field. Structures inside the field gain +50% integrity and resist partial collapses. Lattices must be maintained; breaking the circuit removes the bonus.

### Worlds and Levels

**World 1 – Shallow Bay**  
Basic data types. Gentle tides building to moderate huge waves. 5 levels.  
Focus: learning organization and simple containment.

**World 2 – Coral Reef Archive**  
Mixed and nested data. Stronger waves and first major obstacles. 6 levels.  
Focus: multi-layer walls and purification of corruption.

**World 3 – Abyssal Depths**  
Complex hierarchical data. Massive waves and entropy surges. 7 levels.  
Focus: deep anchors and dual containment.

Each level increases wave frequency, data chaos, and obstacle intensity. Completing a world unlocks the next.

### Major Obstacles and Solutions

- **Data Corruption**: Random blocks become unstable and reduce nearby integrity.  
  **Solution**: Purify by reorganizing the corrupted block with an adjacent matching type or spending a special Light Phase action.

- **Entropy Surge**: A special wave that ignores standard containment.  
  **Solution**: Build dual-layer walls (two parallel structures) or activate a temporary Seal during Light Phase.

- **Tidal Rip**: Pulls structures seaward, reducing effective integrity.  
  **Solution**: Place Deep Anchor blocks (higher cost) at the base of key structures.

## Tech Stack

- Unity 2022 LTS or later (Android build target)
- C# scripts
- 2D sprites and tilemaps (original art generated for this project)
- Simple grid-based placement

## Project Structure

```
Assets/
  Scripts/
    DataOrganizer.cs
    Structure.cs
    WaveManager.cs
    GameManager.cs
    LevelData.cs
  Art/          (import generated sprites here)
Docs/
  GameDesign.md
```

## Setup

1. Create a new Unity 2D project.
2. Copy the Scripts folder into Assets/Scripts.
3. Import the art assets into Assets/Art.
4. Create a main scene with a grid, ocean edge, and UI for data organization.
5. Attach GameManager to an empty GameObject.
6. Build for Android.

## Original Art

All concept and sprite art for this project is original and generated specifically for TideForge Defense. See the Assets/Art folder (or conversation images) for wave, tower, data block, and background assets.

## License

MIT – feel free to expand, study, or use as portfolio material.

## Author

Megan Brackat (Annabr04)  
CS student at SNHU | Pharmacy technician  
Portfolio project demonstrating data organization, modular structure systems, and mobile game architecture.
