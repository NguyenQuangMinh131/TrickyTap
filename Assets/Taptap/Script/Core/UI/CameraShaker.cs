using UnityEngine;
using System.Collections;

public class CameraShaker : MonoBehaviour
{
    Vector3 basePos;
    Coroutine co;

    void Awake(){ basePos = transform.localPosition; }

    public void Shake(float amplitude = 0.18f, float duration = 0.15f, float frequency = 35f)
    {
        if (co != null) StopCoroutine(co);
        co = StartCoroutine(ShakeCo(amplitude, duration, frequency));
    }

    IEnumerator ShakeCo(float amp, float dur, float freq)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = 1f - Mathf.Clamp01(t / dur); // fade out
            float ox = (Mathf.PerlinNoise(0, Time.unscaledTime * freq) - 0.5f) * 2f;
            float oy = (Mathf.PerlinNoise(1, Time.unscaledTime * freq) - 0.5f) * 2f;
            transform.localPosition = basePos + new Vector3(ox, oy, 0f) * (amp * k);
            yield return null;
        }
        transform.localPosition = basePos;
        co = null;
    }
}