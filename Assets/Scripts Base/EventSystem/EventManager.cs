using System;
using System.Diagnostics.Tracing;
using System.Net.Http.Headers;
using UnityEngine;

public class BattleEventManager : MonoBehaviour
{
    [SerializeField] public EventData eventoDeCombateTeste ;
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            ExecutarEvento(eventoDeCombateTeste);
        }
        
    }



    public void ExecutarEvento(EventData evento)
    {
        if (RunManager.Instance.Dados.energy < evento.custoEnergia) return;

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

                ChamarEventoLoja(evento);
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

        
    }
    /*
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            EventBuff buffteste = new EventBuff();
            buffteste.atributo = UnitStatus.StatsType.ataque;
            buffteste.status = TipoStatus.Ataque;
            buffteste.tipoModificador = TipoModificador.flat;
            buffteste.valor = 1;

            RunManager.Instance.Dados.eventBuffs.Add(buffteste);
            Debug.Log("aducionando buff de teste:" + buffteste);
        }
        
    }*/

    public void ChamarTelaDeEventos()
    {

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
    private void ChamarEventoLoja(EventData eventData) {
        
    }
    private void ChamarEventoCombateNormal(EventData eventData) {

        CombatManager.Instance.IniciarCombate(eventData.combat);

    }
    private void ChamarEventoCombateDificil(EventData eventData) {
    }
    private void ChamarEventoBoss(EventData eventData) { }



}
