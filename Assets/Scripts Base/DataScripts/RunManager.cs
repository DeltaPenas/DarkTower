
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
        LimparListaDeUnidades();

        foreach(Unidade unidade in TurnManager.Instance.unidadesPlayer)
        {
            if (!unidade.EstaMorta)
            {
                Dados.unidadesVivas.Add(unidade);
                Debug.Log("Unidade adicionada a Lista: " + unidade.unitData.nome);
            }
            else
            {
                Debug.Log($"A unidade {unidade.unitData.nome} está morta ou invalida, na proxima partida, ela não será Spawnada");
            }
        }
    }
    public void LimparListaDeUnidades()
    {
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
}
