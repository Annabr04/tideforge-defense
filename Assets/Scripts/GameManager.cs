using UnityEngine;

/// <summary>
/// Central coordinator for the game. Handles structure placement checks,
/// containment lattice detection, obstacle resolution, and level progression.
/// </summary>
public class GameManager : MonoBehaviour
{
    public DataOrganizer dataOrganizer;
    public WaveManager waveManager;

    public void ApplyDamageToStructures(int damage, bool isFinal)
    {
        Structure[] structures = FindObjectsOfType<Structure>();
        foreach (var structure in structures)
        {
            structure.ApplyWaveDamage(damage, isFinal);
        }
    }

    public void BeginLightPhase()
    {
        // Enable building UI, repair actions, obstacle resolution
        Debug.Log("Light Phase begins. Organize, build, and stabilize.");
    }

    /// <summary>
    /// Rule for Anchor Lattice containment.
    /// Called when blocks are placed or removed.
    /// </summary>
    public void CheckContainmentLattices()
    {
        // Simplified: in a real grid, scan for closed circuits of BooleanAnchor blocks.
        // For prototype, flag structures that have enough nearby anchors.
        Structure[] structures = FindObjectsOfType<Structure>();
        foreach (var structure in structures)
        {
            // Placeholder logic – expand with actual grid adjacency checks
            bool hasLattice = dataOrganizer.GetBlockCount(DataOrganizer.BlockType.BooleanAnchor) >= 4;
            structure.SetContained(hasLattice);
        }
    }

    public void ResolveObstacle(string obstacleType)
    {
        switch (obstacleType)
        {
            case "Corruption":
                // Player must reorganize adjacent matching block
                Debug.Log("Corruption purified by reorganization.");
                break;
            case "EntropySurge":
                // Require dual-layer or temporary seal
                Debug.Log("Entropy Surge resisted by dual containment.");
                break;
            case "TidalRip":
                // Require DeepAnchor placement
                Debug.Log("Tidal Rip secured with deep anchors.");
                break;
        }
    }
}
