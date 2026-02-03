using UnityEngine;
using UnityEngine.UI;

public class UIHealthCounter : MonoBehaviour
{
    [SerializeField] PlayerClass pc;
    [SerializeField] Slider bar;

    void Start()
    {
        PlayerClass player = GameObject.FindWithTag("Player").GetComponent<PlayerClass>();
        UpdateHealth(player.health, player.maxHealth);
    }

    void OnEnable()
    {
        pc.OnHealthChanged += UpdateHealth;
    }

    void OnDisable()
    {
        pc.OnHealthChanged -= UpdateHealth;
    }

    void UpdateHealth(float value, float maxValue)
    {
        bar.maxValue = maxValue;
        bar.value = value;
    }
}
