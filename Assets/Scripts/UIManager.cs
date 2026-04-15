using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public WaveManager WaveManager;
    public TextMeshProUGUI waveText;
    public HealthBar healthBar;

    private int lastKnownHealth = -1;

    void Start()
    {
        WaveManager = FindFirstObjectByType<WaveManager>();

        GameManager.InitializeHealthBar();
    }

    void Update()
    {
        moneyText.text = $"{GameManager.PlayerMoney}";
        waveText.text = $"{WaveManager.CurrentWave}/{WaveManager.TotalWaves}";

        // Update health bar when health changes
        if (healthBar != null && GameManager.CastleHealth != lastKnownHealth)
        {
            healthBar.SetHealth(GameManager.CastleHealth);
            lastKnownHealth = GameManager.CastleHealth;
        }
    }
}