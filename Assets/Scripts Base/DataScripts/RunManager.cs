using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public RunData Dados;
   

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        IniciarPartida();
    }

    public void AtualizarUnidadesVivas()
    {
        Dados.unidadesVivas.Clear();

        foreach (Unidade unidade in TurnManager.Instance.unidadesPlayer)
        {
            if (unidade != null && !unidade.EstaMorta)
            {
                Dados.unidadesVivas.Add(unidade.unitData);
            }
        }
    }

    public void LimparListaDeUnidades()
    {
        Debug.Log("Limpando Lista De Unidades");
        Dados.unidadesVivas.Clear();
        
    }

    public void IniciarPartida()
    {
        Dados = new RunData();
    }

    public void EncerrarPartida()
    {
        Dados = null;
    }
    public void SairDoJogo()
    {
        Application.Quit();
    }
}
