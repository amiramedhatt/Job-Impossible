using UnityEngine;
using System.Collections;

public class ChestLid : MonoBehaviour
{
    [SerializeField] float duration = 1.2f;
    [SerializeField] Vector3 openAngle = new Vector3(0f, 0f, -90f);

    [Header("VFX")]
    [SerializeField] GameObject confettiPrefab;   // SimpleConfettiFlow_Spark
    [SerializeField] Transform vfxSpawnPoint;     // empty object inside the chest
    [SerializeField, Range(0f, 1f)] float vfxAt = 0.3f; // fires when lid is 30% open
    [SerializeField] float vfxLifetime = 5f;

    public bool opened;

    public void Open()
    {
        if (opened) return;
        opened = true;
        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        Quaternion start = transform.localRotation;   // local, to match what we assign below
        Quaternion target = start * Quaternion.Euler(openAngle);
        float t = 0f;
        bool vfxPlayed = false;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.localRotation = Quaternion.Slerp(start, target, Mathf.SmoothStep(0f, 1f, t));

            if (!vfxPlayed && t >= vfxAt)   // this was missing
            {
                vfxPlayed = true;
                PlayVFX();
            }

            yield return null;
        }

        transform.localRotation = target;
    }

    void PlayVFX()
    {
        Debug.Log("PlayVFX called");

        if (confettiPrefab == null || vfxSpawnPoint == null)
        {
            Debug.LogWarning("Confetti prefab or spawn point is missing!");
            return;
        }

        GameObject fx = Instantiate(confettiPrefab, vfxSpawnPoint.position, vfxSpawnPoint.rotation);
        Destroy(fx, vfxLifetime);
    }
}