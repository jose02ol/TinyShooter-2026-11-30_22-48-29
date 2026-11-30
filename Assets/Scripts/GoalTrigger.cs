
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private string nextLevel = "ESCENA 2";
    public static int scoreNivel1 = 0;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInputController1 player =
            other.GetComponentInParent<PlayerInputController1>();
            scoreNivel1 = player.GetEnergyCount();

        if (player != null)
        {
            SceneManager.LoadScene(nextLevel);
        }
    }
}

