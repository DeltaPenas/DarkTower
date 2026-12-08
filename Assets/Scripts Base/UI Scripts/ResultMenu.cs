using UnityEngine;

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





}