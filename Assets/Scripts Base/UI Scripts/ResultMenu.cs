using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultMenu : MonoBehaviour
{

    [SerializeField] GameObject telaVitoria;
    [SerializeField] GameObject telaDerrota;

    public void ChamarResultado(Team time)
    {
        ActionMenu.Instance.EsconderAçõesPrincipais();
        ActionMenu.Instance.EsconderMenuPrincipal();

        if (time == Team.Player)
        {
            ConfigurarTelaVitoria();
        }
        else if(time == Team.Inimigos)
        {
            ConfigurarTelaDerrota();
        }
    }


    private void ConfigurarTelaVitoria()
    {
        telaVitoria.SetActive(true);
    }

    private void ConfigurarTelaDerrota()
    {
        telaDerrota.SetActive(true);
    }

    public void SairDaRun()
    {
        RunManager.Instance.EncerrarPartida();
        
    }
    public void ContinuarRun()
    {
        RunManager.Instance.Dados.qtdPartidas++;
        RunManager.Instance.Dados.qtdInimigos++;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);





    }
    public void ReiniciarRun()
    {
        RunManager.Instance.EncerrarPartida();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }





}