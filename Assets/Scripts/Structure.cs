using UnityEngine;

/// <summary>
/// Represents a modular coastal structure built from organized data blocks.
/// Tracks integrity and containment status.
/// </summary>
public class Structure : MonoBehaviour
{
    public int baseIntegrity = 100;
    public int currentIntegrity;
    public bool isContained;
    public bool isComplete;
    public bool isSteady;

    private void Start()
    {
        currentIntegrity = baseIntegrity;
    }

    public void ApplyWaveDamage(int damage, bool isFinalWave)
    {
        int effectiveDamage = isContained ? Mathf.RoundToInt(damage * 0.5f) : damage;
        currentIntegrity -= effectiveDamage;

        if (currentIntegrity <= 0)
        {
            Collapse();
        }
        else if (isFinalWave && !isSteady)
        {
            Collapse();
        }
    }

    public void Repair(int amount)
    {
        currentIntegrity = Mathf.Min(baseIntegrity, currentIntegrity + amount);
        CheckSteady();
    }

    private void CheckSteady()
    {
        isSteady = currentIntegrity >= baseIntegrity * 0.8f && isComplete;
    }

    private void Collapse()
    {
        // Structure falls. Notify GameManager.
        Debug.Log("Structure collapsed under the wave.");
        // Destroy or disable
    }

    public void SetContained(bool contained)
    {
        isContained = contained;
    }
}
