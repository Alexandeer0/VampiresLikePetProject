using UnityEngine;
using UnityEngine.UI;

public class UIExpCounter : MonoBehaviour
{
    [SerializeField] PlayerClass pc;
    [SerializeField] Slider bar;

    void Start()
    {
        PlayerClass player = GameObject.FindWithTag("Player").GetComponent<PlayerClass>();
        UpdateExp(player.exp);
    }

    void OnEnable()
    {
        pc.OnExpChanged += UpdateExp;
    }

    void OnDisable()
    {
        pc.OnExpChanged -= UpdateExp;
    }

    void UpdateExp(float value)
    {
        bar.value = value;
    }
}
