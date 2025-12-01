using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class PlacementManager : MonoBehaviour
{
    public static PlacementManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public Tilemap groundTilemap;

    [Header("Logic")]
    public Tilemap playerZoneTilemap;
    public GameObject unitPrefabBase;

    [Header("Deck Setup")]
    public List<ScriptableObject> fullDeck = new List<ScriptableObject>();

    private ScriptableObject[] hand = new ScriptableObject[4];
    private ScriptableObject[] waitPile = new ScriptableObject[4];
    private int selectedHandIndex = 0;
    private System.Random rng = new System.Random();


    void Start()
    {
        TargetManager.GroundTilemap = groundTilemap;

        if (fullDeck.Count != 8)
        {
            Debug.LogError("DECK ANDA HARUS BERISI TEPAT 8 KARTU! Saat ini: " + fullDeck.Count);
            return;
        }

        // 1. Acak 'fullDeck' satu kali
        ShuffleFullDeck();

        // 2. Bagi deck menjadi 'hand' dan 'waitPile'
        for (int i = 0; i < 4; i++)
        {
            hand[i] = fullDeck[i];
            waitPile[i] = fullDeck[i + 4];
        }

        // 3. Update UI untuk 4 kartu pertama
        for (int i = 0; i < 4; i++)
        {
            if (UIManager.Instance != null)
                UIManager.Instance.UpdateHandUI(i, hand[i]);
        }

        // 4. Pilih kartu pertama secara default
        SelectCard(-1);
    }

    void Update()
    {
        if (GameManager.Instance.isGamePaused) return;
        if (Input.mousePosition.x < 0 || Input.mousePosition.x > Screen.width ||
            Input.mousePosition.y < 0 || Input.mousePosition.y > Screen.height)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.gameHasEnded)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (selectedHandIndex == -1)
            {
                Debug.Log("Tidak ada kartu yang dipilih untuk dimainkan!");
                return;
            }

            ScriptableObject cardToPlay = hand[selectedHandIndex];

            int cost = 0;
            if (cardToPlay is UnitData)
                cost = ((UnitData)cardToPlay).energyCost;
            else if (cardToPlay is SpellData)
                cost = ((SpellData)cardToPlay).energyCost;

            if (!ResourceManager.Instance.EnergyCheck(cost))
            {
                Debug.Log("Energi tidak cukup!");
                return;
            }

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (cardToPlay is UnitData)
            {
                UnitData unitCard = (UnitData)cardToPlay;
                Vector3Int cellPosition = groundTilemap.WorldToCell(mouseWorldPos);

                if (!playerZoneTilemap.HasTile(cellPosition))
                {
                    Debug.Log("Hanya bisa menaruh unit di area Anda!");
                    return;
                }

                GameObject prefabToSpawn = unitCard.unitPrefab;
                if (prefabToSpawn == null)
                {
                    prefabToSpawn = unitPrefabBase;
                }

                Vector3 cellCenterPos = groundTilemap.GetCellCenterWorld(cellPosition);
                cellCenterPos.z = 0;
                GameObject newUnitObj = Instantiate(prefabToSpawn, cellCenterPos, Quaternion.identity);
                newUnitObj.GetComponent<Unit>().Initialize(unitCard);
            }
            else if (cardToPlay is SpellData)
            {
                SpellData spellCard = (SpellData)cardToPlay;
                Vector3Int cellPosition = groundTilemap.WorldToCell(mouseWorldPos);
                if (!groundTilemap.HasTile(cellPosition))
                {
                    Debug.Log("Tidak bisa melempar spell di luar arena!");
                    return;
                }
                if (spellCard.projectilePrefab != null)
                {
                    Vector3 startPos = TargetManager.PlayerCastleTarget.position;
                    Vector3 targetPos = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0);
                    GameObject projObj = Instantiate(spellCard.projectilePrefab, startPos, Quaternion.identity);
                    projObj.GetComponent<FireballProjectile>().Initialize(targetPos, spellCard, UnitData.Team.Player);
                }
                else
                {
                    Vector3 spawnPos = new Vector3(mouseWorldPos.x, mouseWorldPos.y, 0);
                    GameObject effectObj = Instantiate(spellCard.explosionEffectPrefab, spawnPos, Quaternion.identity);
                    TornadoEffect tornadoScript = effectObj.GetComponent<TornadoEffect>();
                    if (tornadoScript != null)
                        tornadoScript.Initialize(spellCard, UnitData.Team.Player);
                    else if (effectObj.GetComponent<SpellEffect>() != null)
                        effectObj.GetComponent<SpellEffect>().Initialize(spellCard, UnitData.Team.Player);
                }
            }

            CycleCard(selectedHandIndex);
            SelectCard(-1);
        }
    }


    public void SelectCard(int index)
    {
        if (index < 0 || index >= hand.Length)
        {
            selectedHandIndex = -1;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.SetSelectedCard(-1);
            }
            Debug.Log("Tidak ada kartu terpilih.");
        }
        else
        {
            selectedHandIndex = index;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.SetSelectedCard(index);
            }
            Debug.Log("Kartu terpilih: " + hand[selectedHandIndex].name);
        }
    }

    void ShuffleFullDeck()
    {
        int n = fullDeck.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            ScriptableObject value = fullDeck[k];
            fullDeck[k] = fullDeck[n];
            fullDeck[n] = value;
        }
    }

    void CycleCard(int playedCardIndex)
    {
        // 1. Ambil kartu yang baru saja dimainkan
        ScriptableObject cardJustPlayed = hand[playedCardIndex];

        // 2. Ambil kartu berikutnya dari 'antrian'
        ScriptableObject nextCardToDraw = waitPile[0];

        // 3. Geser 'antrian' (waitPile)
        for (int i = 0; i < waitPile.Length - 1; i++)
        {
            waitPile[i] = waitPile[i + 1];
        }

        // 4. Masukkan kartu yang dimainkan ke slot terakhir 'antrian'
        waitPile[waitPile.Length - 1] = cardJustPlayed;

        // 5. Masukkan kartu baru ke 'tangan'
        hand[playedCardIndex] = nextCardToDraw;

        // 6. Perbarui UI hanya untuk slot yang berubah
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHandUI(playedCardIndex, nextCardToDraw);
        }
    }
}