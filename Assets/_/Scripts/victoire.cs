using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuVictoire : MonoBehaviour
{
    public void Recommencer()
    {
        SceneManager.LoadScene("Jeu");
    }

    public void Accueil()
    {
        SceneManager.LoadScene("Menu");
    }
}