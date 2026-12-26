using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultMenu : MonoBehaviour
{

    [SerializeField] GameObject telaVitoria;
    [SerializeField] GameObject telaDerrota;
    [SerializeField] GameObject telaDeConclusão;

    public void ChamarResultado(Team time)
    {
        ActionMenu.Instance.EsconderTudo();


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
        if (RunManager.Instance.Dados.combatesConcluidos > 5)
        {
            telaDeConclusão.SetActive(true);
        }
        else
        {
            telaVitoria.SetActive(true);
        }    
    }

    private void ConfigurarTelaDerrota()
    {
        telaDerrota.SetActive(true);
        
    }

    public void SairDaRun()
    {
        RunManager.Instance.EncerrarPartida();
        SceneManager.LoadScene("Menu");
        
    }
    public void ContinuarRun()
    {
        CombatManager.Instance.VoltarParaEventos();
    }
    public void ReiniciarRun()
    {
        RunManager.Instance.EncerrarPartida();
        SceneManager.LoadScene("EventScene");
    }

    public void FecharJogo()
    {
        Application.Quit(); 
    }

    





}