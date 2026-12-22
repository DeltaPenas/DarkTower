using UnityEngine;
using UnityEngine.SceneManagement;

public class InitMenu : MonoBehaviour
{
    



    public void CarregarCenaDeTeste()
    {
        SceneManager.LoadScene("EventScene");
    }
    public void SairDoJogo()
    {
        Application.Quit();
    }



}
