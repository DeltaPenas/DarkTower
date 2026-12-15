using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int largura, altura;
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private Transform camPos;
    [SerializeField] private Vector2 cellSize = Vector2.one;
    private Tile[,] tiles;
    public static GridManager Instance;

    private void Awake()
    {
        Instance = this;
        //GerarGrid();
    }

    private static readonly Vector2Int[] direcoes =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public List<Tile> GetVizinhos(Tile tile)
    {
        List<Tile> vizinhos = new();

        foreach (Vector2Int dir in direcoes)
        {
            Tile vizinho = GetTilePos(tile.GridPosition + dir);

            if(vizinho != null)
            {
                vizinhos.Add(vizinho);
            }
        }

        return vizinhos;

    }



    void GerarGrid()
    {
        tiles = new Tile[largura, altura];
        for (int x =0; x < largura; x++)
        {
            for(int y=0; y < altura; y++)
            {
                var spawnTile = Instantiate(tilePrefab, new Vector3(x,y, 0), Quaternion.identity, transform);
                spawnTile.name = $"Tile: {x} e {y}";

                var ehOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                spawnTile.Inicializar(ehOffset, new Vector2Int(x, y));

                tiles[x, y] = spawnTile;
            }
        }
        camPos.transform.position = new Vector3((float)largura/2 - 0.5f,(float)altura/2 - 1f, -10);
    }
    public void GerarGridRef(int altura, int largura, Vector3 origem)
    {
        this.altura = altura;
        this.largura = largura;

        tiles = new Tile[largura, altura];

        for(int x=0; x < largura; x++)
        {
            for (int y=0; y < altura; y++)
            {
                Vector3 posicao = origem + new Vector3(
                   x * cellSize.x,
                   y * cellSize.y,
                   0
               );

                Tile newTile = Instantiate(tilePrefab, posicao, Quaternion.identity, transform);
                newTile.name = $"Tile:{x} & {y}.";

                var ehOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                newTile.Inicializar(ehOffset, new Vector2Int(x,y));

                tiles[x, y] = newTile;
            }
        }
    

    }

    public Tile GetTilePos(Vector2Int pos)
    {
        if (pos.x < 0 || pos.x >= largura)
            return null;

        if (pos.y < 0 || pos.y >= altura)
            return null;

        return tiles[pos.x, pos.y];
    }
    public Tile GetTileAleatorioLivre()
    {
        List<Tile> tilesLivres = new();

        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                Tile tile = tiles[x, y];

                if (!tile.EstaOcupada)
                {
                    tilesLivres.Add(tile);
                }
            }
        }

        if (tilesLivres.Count == 0)
            return null;

        int indice = UnityEngine.Random.Range(0, tilesLivres.Count);

        return tilesLivres[indice];
    }


    public List<Tile> GetTilesEmAlcance(Tile origem, int alcance)
    {
        List<Tile> resultado = new();

        Queue<(Tile tile, int distancia)> fila = new();

        HashSet<Tile> visitados = new();

        fila.Enqueue((origem, 0));

        visitados.Add(origem);

        while (fila.Count > 0)
        {
            var atual = fila.Dequeue();

            resultado.Add(atual.tile);

            if (atual.distancia >= alcance)
                continue;

            foreach (Tile vizinho in GetVizinhos(atual.tile))
            {
                if (visitados.Contains(vizinho))
                    continue;

                visitados.Add(vizinho);

                fila.Enqueue((vizinho, atual.distancia + 1));
            }
        }

        return resultado;
    }
    public List<Tile> EncontrarCaminho(Tile inicio, Tile destino)
    {
        Queue<Tile> fila = new();
        HashSet<Tile> visitados = new();
        Dictionary<Tile, Tile> veioDe = new();
        List<Tile> caminho = new();

        fila.Enqueue(inicio);
        visitados.Add(inicio);
        
        while(fila.Count > 0)
        {
            Tile Atual = fila.Dequeue();
            if(Atual == destino) break;


            foreach(Tile vizinho in GetVizinhos(Atual))
            {
                if(visitados.Contains(vizinho)) continue;
                if (vizinho.EstaOcupada && vizinho != destino)continue;

                veioDe[vizinho] = Atual;

                visitados.Add(vizinho);
                fila.Enqueue(vizinho);

            }

        }
         if (!veioDe.ContainsKey(destino))
        {
            Debug.Log($"Não encontrou caminho de {inicio.GridPosition} até {destino.GridPosition}");
            return new List<Tile>();
        }

        Tile atual = destino;
        while(atual != inicio)
        {
            caminho.Add(atual);
            atual = veioDe[atual];
        }

        caminho.Reverse();
        return caminho;
    }

    public List<Unidade> EncontrarAlvos(Tile tileSelecionada)
    {
        List<Unidade> alvos = new();

        if(tileSelecionada.UnidadeAtual != null)
        {
            alvos.Add(tileSelecionada.UnidadeAtual);
        }

        return alvos;
    }
        
}
