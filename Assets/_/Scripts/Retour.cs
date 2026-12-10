using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsMenu : MonoBehaviour
{
    public void RetourMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}