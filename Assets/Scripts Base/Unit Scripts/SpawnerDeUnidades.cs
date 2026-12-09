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

    [SerializeField] private Unidade unidadeMago;
    [SerializeField] private Unidade unidadeGuarda;
    [SerializeField] private Unidade unidadeClerigo;


    [SerializeField] private GridManager grid;

    public void Awake()
    {
        Instance = this;
    }


    public void Start()
    {
        InicializarEquipe();

        SpawnarAliados();
        SpawnarInimigos();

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

    private void SpawnarInimigos()
    {
        for (int i = 1; i <= RunManager.Instance.Dados.qtdInimigos; i++)
        {
            Tile tileLivre = GridManager.Instance.GetTileAleatorioLivre();

            Spawn(GetInimigoValidoAleatorio().unitData, tileLivre);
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