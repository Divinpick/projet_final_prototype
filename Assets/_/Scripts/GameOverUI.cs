using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuFin : MonoBehaviour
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