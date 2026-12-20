using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Net.Http.Headers;
using UnityEngine;


public class BattleEventManager : MonoBehaviour
{
    [SerializeField] public EventData eventoDeCombateTeste ;
    [SerializeField] private StoreManager storeManager ;

    [Header("Catalogo de eventos")]

    [SerializeField] private List<EventData> eventosNaoCombate;
    [SerializeField] private EventData combateNormal;
    [SerializeField] private EventData combateDificil;
    [SerializeField] private EventData boss;
    [SerializeField] private EventData loja;


    private void Awake()
    {
        storeManager = GetComponent<StoreManager>();
    }

    public void ExecutarEvento(EventData evento)
    {
        if (RunManager.Instance.Dados.energy < evento.custoEnergia) {
            Debug.Log("Energia insuficiente");
                return;
        } 

        switch (evento.tipoDeEvento)
        {
            case EventEnum.EspecificCharacter:

                ChamarEventoUnidadeEspecifica(evento, 0);
                break;
            case EventEnum.EspecificItem:

                ChamarEventoItemEspecifico(evento, 0);
                break;
            case EventEnum.RandomCharacter:

                ChamarEventoUnidadeAleatoria(evento);
                break;
            case EventEnum.PartyBuff:

                ChamarEventoBuffParty(evento);
                break;
            case EventEnum.RandomItem:

                ChamarEventoItemAleatorio(evento);
                break;
            case EventEnum.Store:

                ChamarEventoLoja();
                break;
            case EventEnum.CombatNormal:

                ChamarEventoCombateNormal(evento);
                break;
            case EventEnum.CombatHard:

                ChamarEventoCombateDificil(evento);
                break;
            case EventEnum.Boss:

                ChamarEventoBoss(evento);
                break;
        }

        // Desconta a energia após executar o evento
        if (evento.tipoDeEvento != EventEnum.CombatNormal &&
            evento.tipoDeEvento != EventEnum.CombatHard &&
            evento.tipoDeEvento != EventEnum.Boss &&
            evento.tipoDeEvento != EventEnum.Store) 
            
        {
            RunManager.Instance.Dados.energy -= evento.custoEnergia;

            if(evento.cartaAlocada != null)
            {
                Destroy(evento.cartaAlocada.gameObject);
            }
        }


    }

    public List<EventData> GerarEventos()
    {
        List<EventData> eventos = new();

        int combatesConcluidos = RunManager.Instance.Dados.combatesConcluidos;

        //Eventos obrigatorios
        if (combatesConcluidos >= 5)
        {
            eventos.Add(boss);
            return eventos;
        }
        else
        {
            eventos.Add(combateNormal);
            eventos.Add(combateDificil);
        }

        
        int quantidade = 3;

        List<EventData> disponiveis = new(eventosNaoCombate);

        //Chance de 50% de incluir a loja
        bool incluirLoja = UnityEngine.Random.value <= 0.5f;

        if (incluirLoja)
        {
            eventos.Add(loja);
            quantidade--;
        }

        
        for (int i = 0; i < quantidade && disponiveis.Count > 0; i++)
        {
            int index = UnityEngine.Random.Range(0, disponiveis.Count);

            eventos.Add(disponiveis[index]);
            disponiveis.RemoveAt(index);
        }

        return eventos;
    }



    private void ChamarEventoUnidadeAleatoria(EventData eventData)
    {
        int randomIndex = UnityEngine.Random.Range(0, eventData.unidades.Count);
        RunManager.Instance.Dados.unidadesVivas.Add(eventData.unidades[randomIndex]);
    }

    private void ChamarEventoUnidadeEspecifica(EventData eventData, int index)
    {
        RunManager.Instance.Dados.unidadesVivas.Add(eventData.unidades[index]);

    }
    private void ChamarEventoBuffParty(EventData evento)
    {
        EventBuff newEventBuff = new();
        newEventBuff.nome = evento.nomeBuff;
        newEventBuff.atributo = evento.atributoBuff;
        newEventBuff.status = evento.statusBuff;
        newEventBuff.valor = evento.valorBuff;


        RunManager.Instance.Dados.eventBuffs.Add(newEventBuff);
       
    }

    private void ChamarEventoItemEspecifico(EventData evento, int index)
    {
        RunManager.Instance.Dados.inventarioSalvo.Add(evento.item[index]);
    }
    private void ChamarEventoItemAleatorio(EventData eventData)
    {
        int randomIndex = UnityEngine.Random.Range(0, eventData.item.Count);
        RunManager.Instance.Dados.inventarioSalvo.Add(eventData.item[randomIndex]);
    }
    private void ChamarEventoLoja() {
        storeManager.ChamarLoja();
    }
    private void ChamarEventoCombateNormal(EventData eventData) {

        CombatManager.Instance.IniciarCombate(eventData.combat);

    }
    private void ChamarEventoCombateDificil(EventData eventData) {
        CombatManager.Instance.IniciarCombate(eventData.combat);
    }
    private void ChamarEventoBoss(EventData eventData) {
        CombatManager.Instance.IniciarCombate(eventData.combat);
    }



}
