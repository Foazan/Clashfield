using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Game Timer")]
    public TextMeshProUGUI timerText;

    public static UIManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        uiAudioSource = GetComponent<AudioSource>();
    }

    [Header("Hand UI")]
    public List<CardUI> handCardSlots = new List<CardUI>(4);

    [Header("UI Elements")]
    public GameObject startGamePanel;
    public GameObject inGameUIPanel;
    public Image energyBarFillImage;
    public TextMeshProUGUI energiText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel; 
    public TextMeshProUGUI winnerText;

    [Header("UI Sounds")]
    public AudioClip cardSelectSound;
    private AudioSource uiAudioSource;
    public AudioClip genericClickSound;


    void Update()
    {
        UpdateEnergiDisplay();
        UpdateTimerDisplay();
    }

    public void ShowInGameUI(bool show)
    {
        if (inGameUIPanel != null)
            inGameUIPanel.SetActive(show);

        if (startGamePanel != null)
            startGamePanel.SetActive(!show);
    }

    void UpdateTimerDisplay()
    {
        if (GameManager.Instance == null || timerText == null)
            return;

        float time = GameManager.Instance.currentGameTime;

        if (time < 0)
        {
            time = 0;
        }

        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);

        timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
    }

    void UpdateEnergiDisplay()
    {
        if (ResourceManager.Instance == null)
        {
            return;
        }

        float currentEnergi = ResourceManager.Instance.CurrentEnergy;
        float maxEnergi = ResourceManager.Instance.maxEnergy;

        if (energyBarFillImage != null)
        {
            float fillAmount = currentEnergi / maxEnergi;
            energyBarFillImage.fillAmount = fillAmount;
        }

        if (energiText != null)
        {
            int energiSekarang = (int)currentEnergi;
            energiText.text = "ENERGY: " + energiSekarang;
        }
    }

    public void UpdateHandUI(int slotIndex, ScriptableObject cardData)
    {
        if (slotIndex < handCardSlots.Count)
        {
            handCardSlots[slotIndex].UpdateCardVisuals(cardData, slotIndex);
        }
    }

    public void SetSelectedCard(int handIndex)
    {
        if (handIndex != -1)
        {
            // Cek apakah suara & speakernya ada
            if (cardSelectSound != null && uiAudioSource != null)
            {
                // Mainkan suaranya satu kali
                uiAudioSource.PlayOneShot(cardSelectSound);
            }
        }

        for (int i = 0; i < handCardSlots.Count; i++)
        {
            RectTransform cardRect = handCardSlots[i].GetComponent<RectTransform>();

            float originalX = cardRect.anchoredPosition.x;

            if (i == handIndex)
            {
                cardRect.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                cardRect.anchoredPosition = new Vector2(originalX, -40f);

            }
            else
            {
                // Kartu lain: Kembalikan ke normal
                cardRect.localScale = Vector3.one;
                cardRect.anchoredPosition = new Vector2(originalX, -50f);
            }
        }
    }

    public void ShowGameOverScreen(string message)
    {
        gameOverPanel.SetActive(true);

        winnerText.text = message;
    }

    public void OnPlayAgainClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void clickedSound()
    {
        if (genericClickSound != null && uiAudioSource != null)
        {
            uiAudioSource.pitch = Random.Range(0.95f, 1.05f);
            uiAudioSource.volume = 1f;

            uiAudioSource.PlayOneShot(genericClickSound);
        }
    }

    public void OnHotRestartClicked()
    {
        GameManager.skipMenuOnLoad = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnExitButtonClicked()
    {
        Debug.Log("Permintaan Keluar Game...");

        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}