using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StatsPanel : MonoBehaviour
{
    public TextMeshProUGUI nameLabel;

    public Slider healthSlider;
    public Image healthFill;
    public TextMeshProUGUI healthText;

    public void SetStats(string name, StatsClass stats)
    {
        this.nameLabel.text = name;

        this.SetHealth(stats.health, stats.maxHealth);
    }

    public void SetHealth(int health, int maxHealth)
    {
        this.healthText.text = $"{health}/{maxHealth}";
        float healthPercent = (health * 1f) / (maxHealth * 1f);

        this.healthSlider.value = healthPercent;
        if (healthPercent <= 0.25f)
        {
            this.healthFill.color = Color.red;
        }
        else if (healthPercent < 0.5f)
        {
            this.healthFill.color = Color.yellow;
        }
        else 
        {
            this.healthFill.color = Color.green;
        }
    }
}
