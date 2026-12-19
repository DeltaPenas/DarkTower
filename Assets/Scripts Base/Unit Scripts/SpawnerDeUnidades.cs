using System.Collections.Generic;
using Unity.Collections;
using UnityEditor.Purchasing;
using UnityEngine;

public class SpawnerDeUnidades : MonoBehaviour
{
    public static SpawnerDeUnidades Instance;
    public List<Unidade> todasUnidades = new();

    [SerializeField] public List<Unidade> unidadesAliadas;
    [SerializeField] public List<Unidade> unidadesInimigas;
    [SerializeField] private GridManager grid;

    public void Awake()
    {
        Instance = this;
    }


    public void Start()
    {

        PrepararCombate();


    }

    public void PrepararCombate()
    {
        CombatData combate = RunManager.Instance.Dados.combateAtual;

        if (combate == null)
        {
            Debug.LogError("Nenhum combate foi selecionado!");
            return;
        }

        InicializarEquipe();

        SpawnarAliados();
        SpawnarInimigos(combate);

        TurnManager.Instance.CarregarUiDeUnidades();
        TurnManager.Instance.IniciarCombate();
    }


    private void Spawn(UnitData unitData, Tile tile)
    {
        GameObject objeto = Instantiate(unitData.prefab);

        Unidade unidade = objeto.GetComponent<Unidade>();

        if (unidade == null)
        {
            Debug.LogError($"Prefab de {unitData.nome} não possui Unidade!");
            Destroy(objeto);
            return;
        }

        unidade.Spawn(tile);

        todasUnidades.Add(unidade);

        TurnManager.Instance.RegistrarUnidade(unidade);

        if (unidade.unitData.Team == Team.Player)
        {
            tile.SetVisual(TileVisual.Ocupado);
        }
        else
        {
            tile.SetVisual(TileVisual.OcupadoInimigo);
        }
    }


    private Unidade GetInimigoValidoAleatorio()
    {
        int index = UnityEngine.Random.Range(0, unidadesInimigas.Count);
        return unidadesInimigas[index];
    }

    private void SpawnarInimigos(CombatData combate)
    {
        if (combate.inimigos == null || combate.inimigos.Count == 0)
        {
            Debug.LogError("O combate não possui inimigos configurados!");
            return;
        }

        int quantidadeDeInimigosNoCombate = UnityEngine.Random.Range(RunManager.Instance.Dados.combateAtual.quantidadeMinima, RunManager.Instance.Dados.combateAtual.quantidadeMaxima);

        for (int i = 0; i < quantidadeDeInimigosNoCombate; i++)
        {
            Tile tileLivre = GridManager.Instance.GetTileAleatorioLivre();

            int index = Random.Range(0, combate.inimigos.Count);

            Spawn(combate.inimigos[index], tileLivre);
        }
    }

    private void SpawnarAliados()
    {
        int indice = 0;

        foreach (UnitData unitData in RunManager.Instance.Dados.unidadesVivas)
        {
            Tile tile = grid.GetTilePos(new Vector2Int(0, indice));

            Spawn(unitData, tile);

            indice++;
        }
    }

    private void InicializarEquipe()
    {
        if (RunManager.Instance.Dados.equipeInicializada)
            return;

        foreach (Unidade aliado in unidadesAliadas)
        {
            RunManager.Instance.Dados.unidadesVivas.Add(aliado.unitData);
        }

        RunManager.Instance.Dados.equipeInicializada = true;
    }





}