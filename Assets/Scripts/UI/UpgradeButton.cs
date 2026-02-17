using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    Button btn;
    GameController gc;

    void Start()
    {
        btn = GetComponent<Button>();
        gc = GameObject.FindWithTag("Spawner").GetComponent<GameController>();
        btn.onClick.AddListener(ButtonPressed);
    }

    void ButtonPressed()
    {
        gc.UpgradeChoosen(gameObject.name);
    }
}
