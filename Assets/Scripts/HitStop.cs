using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance;

    void Awake() { Instance = this; }

    public void Freeze(float duration, float slowScale = 0.05f)
    {
        StopAllCoroutines(); // so overlapping hits dont fight eachother
        StartCoroutine(FreezeRoutine(duration, slowScale));
    }

    System.Collections.IEnumerator FreezeRoutine(float duration, float slowScale)
    {
        Time.timeScale = slowScale; // near 0 but not 0 so pause checks dont trigger
        yield return new WaitForSeconds(duration);
        Time.timeScale = 1f;
    }
}
