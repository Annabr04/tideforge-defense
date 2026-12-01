using System.Collections;
using UnityEngine;

/// <summary>
/// Manages tides, huge waves, Light Phase, and the Final Wave of the day.
/// </summary>
public class WaveManager : MonoBehaviour
{
    public float tideInterval = 8f;
    public float hugeWaveInterval = 30f;
    public int finalWaveDamage = 80;

    private bool inLightPhase = false;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        StartCoroutine(WaveCycle());
    }

    private IEnumerator WaveCycle()
    {
        while (true)
        {
            // Regular tides
            yield return new WaitForSeconds(tideInterval);
            if (!inLightPhase)
                SendTide();

            // Huge wave
            yield return new WaitForSeconds(hugeWaveInterval - tideInterval);
            if (!inLightPhase)
            {
                SendHugeWave();
                StartLightPhase();
            }
        }
    }

    private void SendTide()
    {
        // Apply light damage to all structures
        gameManager.ApplyDamageToStructures(15, false);
    }

    private void SendHugeWave()
    {
        gameManager.ApplyDamageToStructures(40, false);
    }

    private void StartLightPhase()
    {
        inLightPhase = true;
        gameManager.BeginLightPhase();
        // Light phase lasts a fixed time for building/repair
        Invoke(nameof(EndLightPhase), 20f);
    }

    private void EndLightPhase()
    {
        inLightPhase = false;
        SendFinalWave();
    }

    private void SendFinalWave()
    {
        gameManager.ApplyDamageToStructures(finalWaveDamage, true);
    }
}
