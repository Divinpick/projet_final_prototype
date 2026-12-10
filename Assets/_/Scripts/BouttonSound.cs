using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public AudioSource clickSound;

    public void Jouer()
    {
        clickSound.Play();
        Invoke(nameof(ChargerJeu), 1f);
    }

    public void Credits()
    {
        clickSound.Play();
        Invoke(nameof(ChargerCredits), 1f);
    }

    void ChargerJeu()
    {
        SceneManager.LoadScene("Jeu");
    }

    void ChargerCredits()
    {
        SceneManager.LoadScene("Credits");
    }
}