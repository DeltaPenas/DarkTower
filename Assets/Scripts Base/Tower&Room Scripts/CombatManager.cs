using UnityEngine.SceneManagement;
using UnityEngine;
using Unity.Android.Types;


public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance;

    [Header("Cenas")]
    [SerializeField] private string cenaEventos = "EventScene";
    [SerializeField] private string cenaCombate = "CombatScene";

    private bool combateFinalizado;


    private void Awake()
    {
        Instance = this;
    }

    //chamado na EventScene
    
    public void IniciarCombate(CombatData combate)
    {
        if(combate == null)
        {
            Debug.LogError("Combate não encontrado");
            return;
        }
        RunManager.Instance.Dados.combateAtual = combate;
        SceneManager.LoadScene(cenaCombate);

    }

    public void VitoriaCombate()
    {
        if (combateFinalizado) return;
        combateFinalizado = true;

        CombatData combate = RunManager.Instance.Dados.combateAtual;

        if (combate == null)
        {
            Debug.LogError("Não existe combate registrado!");
            return;
        }

        RunManager.Instance.Dados.coins += combate.moedas;
        RunManager.Instance.Dados.energy += combate.energia;
        RunManager.Instance.Dados.combatesConcluidos++;

        RunManager.Instance.AtualizarUnidadesVivas();
        //metodo futuro pra verificar o inventario
        Debug.Log("Combate concluído! Recompensas entregues.");

        SceneManager.LoadScene(cenaEventos);
    }

     private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

}