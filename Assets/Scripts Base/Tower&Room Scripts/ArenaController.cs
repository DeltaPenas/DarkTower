using UnityEngine;

public class ArenaController : MonoBehaviour
{
    [Header("Config da arena")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private Transform camPos;
    [Header("Dimenções da Arena")]
    [SerializeField] private int largura = 12;
    [SerializeField] private int altura = 6;
    [Header("Config das Salas")]
    [SerializeField] private Room salaDeTestes;


    private void Awake()
    {
        
        Room newRoom = Instantiate(salaDeTestes, this.transform.position, Quaternion.identity);

        gridManager.GerarGridRef(altura, largura, newRoom.gridSpawnPoint.position);

        CentralizarCamera(newRoom);
    }

    private void CentralizarCamera(Room room)
    {
        float centroX = room.gridSpawnPoint.position.x + ((largura - 1) / 2f);
        float centroY = room.gridSpawnPoint.position.y + ((altura - 1) / 2f);

        camPos.transform.position = new Vector3(
            centroX,
            centroY,
            -10
        );
    }

}
