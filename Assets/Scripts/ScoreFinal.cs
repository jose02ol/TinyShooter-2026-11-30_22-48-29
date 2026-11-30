using TMPro;
using UnityEngine;

public class ScoreFinal : MonoBehaviour
{
    [SerializeField]
    private GameObject victoryPanel;

    [SerializeField]
    private TMP_Text scoreText;

    private bool finished = false;

    void Start()
{
    victoryPanel.SetActive(false);
}

    private void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player = other.GetComponentInParent<PlayerInputController1>();

        if (player != null && !finished)
        {
            finished = true;

            int totalScore = GoalTrigger.scoreNivel1 + player.GetEnergyCount();

            victoryPanel.SetActive(true);

            scoreText.text = "¡HAS COMPLETADO EL JUEGO!\n" + "ENERGIAS TOTALES: " + totalScore;

            Time.timeScale = 0f;
        }
    }
}
