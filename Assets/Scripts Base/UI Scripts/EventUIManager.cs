using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventUIManager : MonoBehaviour
{
    [Header("Referencias dos eventos")]

    public GameObject CartaDeEventoPreb;
    public GameObject referenciaDeSpawn;
    public int quantidadeDeEventos = 5;
    private BattleEventManager eventManager;

    [Header("Informações Do Player")]
    public TextMeshProUGUI textSalasConcluidas;
    public TextMeshProUGUI textEnergia;
    public TextMeshProUGUI textMoedas;



    private void Awake()
    {
        eventManager = FindAnyObjectByType<BattleEventManager>();
    }

    private void Start()
    {
        List<EventData> eventos = eventManager.GerarEventos();

        foreach (EventData evento in eventos)
        {
            GameObject card = Instantiate(CartaDeEventoPreb, referenciaDeSpawn.transform);

            EventCard newEventCard = card.GetComponent<EventCard>();
            newEventCard.ConfigurarCarta(evento);
        }

        AtualizarInformaçõesDoPlayer();
    }



    public void IniciarEvento(EventData evento)
    {
        eventManager.ExecutarEvento(evento);
    }

    public void AtualizarInformaçõesDoPlayer()
    {
        textSalasConcluidas.text = $"Completed rooms: {RunManager.Instance.Dados.combatesConcluidos}";
        textEnergia.text = $"Energy: {RunManager.Instance.Dados.energy}";
        textMoedas.text = $"Coins: {RunManager.Instance.Dados.coins}";
    }

    public void InstanciarCartasDeEventos()
    {
        for(int i = 1; i <= quantidadeDeEventos; i++)
        {
            GameObject card = Instantiate(CartaDeEventoPreb, transform); 
            EventCard newEventCard = card.GetComponent<EventCard>();
            newEventCard.ConfigurarCarta(eventManager.eventoDeCombateTeste);
        }
    }
}
