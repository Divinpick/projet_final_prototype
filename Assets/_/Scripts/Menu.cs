using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void Jouer()
    {
        SceneManager.LoadScene("Jeu");
    }

    public void OuvrirCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}