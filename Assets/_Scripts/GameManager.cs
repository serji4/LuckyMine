using UnityEngine;
using TMPro; // Necesario si usas TextMeshPro (recomendado)

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] TextMeshProUGUI scoreText;

    int score;
    int currentEnergy;
    int maxEnergy;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Por si la escena se recarga tras un game over
        Time.timeScale = 1f;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (energyText != null)
            energyText.text = "Energía: " + currentEnergy;

        if (scoreText != null)
            scoreText.text = "Puntos: " + score;
    }

    void OnEnable()
    {
        Block.OnBlockDestroyed += HandleBlockDestroyed;
        PlayerEnergy.OnEnergyChanged += HandleEnergyChanged;
        PlayerEnergy.OnEnergyDepleted += HandleEnergyDepleted;
    }

    void OnDisable()
    {
        Block.OnBlockDestroyed -= HandleBlockDestroyed;
        PlayerEnergy.OnEnergyChanged -= HandleEnergyChanged;
        PlayerEnergy.OnEnergyDepleted -= HandleEnergyDepleted;
    }

    void HandleBlockDestroyed(int points)
    {
        score += points;
        UpdateUI();
    }

    void HandleEnergyChanged(int current, int max)
    {
        currentEnergy = current;
        maxEnergy = max;
        UpdateUI();
    }

    void HandleEnergyDepleted()
    {
        Time.timeScale = 0f;
        Debug.Log("Loop finalizado! A dormir");
    }
}