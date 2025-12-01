using UnityEngine;

public class HealEffect : MonoBehaviour
{
    // Variabel untuk berapa lama efek akan hidup
    public float duration = 1.5f;

    void Start()
    {
        // Hancurkan efek setelah durasi tertentu
        Destroy(gameObject, duration);
    }
}