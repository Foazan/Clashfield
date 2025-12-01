using UnityEngine;

// Script ini akan otomatis meng-inisialisasi unit
// dan mendaftarkannya sebagai target kastil.
public class UnitAutoInitialize : MonoBehaviour
{
    public UnitData dataToLoad;

    void Awake()
    {
        // 1. Cek apakah datanya sudah ada
        if (dataToLoad == null)
        {
            Debug.LogError("Tolong assign UnitData di UnitAutoInitialize!", gameObject);
            return;
        }

        // 2. Inisialisasi diri sendiri (panggil script Unit.cs)
        GetComponent<Unit>().Initialize(dataToLoad);

        // 3. "Umumkan" lokasi transform ini ke TargetManager
        if (dataToLoad.team == UnitData.Team.Player)
        {
            TargetManager.PlayerCastleTarget = transform;
        }
        else if (dataToLoad.team == UnitData.Team.Enemy)
        {
            TargetManager.EnemyCastleTarget = transform;
        }
    }
}