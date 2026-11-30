
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private TMP_Text _energyText;

    public void UpdateHealth(int health)
    {
        _healthText.text = "VIDA: " + health + "/5";
    }

    public void UpdateEnergy(int energy)
    {
        _energyText.text = "Energía: " + energy;
    }
}

