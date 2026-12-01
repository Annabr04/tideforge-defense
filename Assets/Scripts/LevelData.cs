using UnityEngine;

/// <summary>
/// Data for levels and worlds.
/// </summary>
[CreateAssetMenu(fileName = "LevelData", menuName = "TideForge/LevelData")]
public class LevelData : ScriptableObject
{
    public string worldName;
    public int levelNumber;
    public int waveIntensityMultiplier = 1;
    public int requiredIntegrityPercent = 80;
    public string[] activeObstacles;

    public string GetWorldDescription()
    {
        return worldName switch
        {
            "Shallow Bay" => "Gentle tides. Learn to organize basic data into stable structures.",
            "Coral Reef Archive" => "Mixed data streams. First major obstacles appear.",
            "Abyssal Depths" => "Complex hierarchical data and massive final waves.",
            _ => "Unknown waters."
        };
    }
}
