using System.Diagnostics.Tracing;
using System.Net.Http.Headers;
using UnityEngine;

public class BattleEventManager : MonoBehaviour
{
    
    

    public void ExecutarEvento(EventData evento)
    {

        switch (evento.tipoDeEvento)
        {
            case EventEnum.EspecificCharacter:
                return;
                break;
            case EventEnum.EspecificItem:
                return;
                break;
            case EventEnum.RandomCharacter:
                return;
                break;
            case EventEnum.PartyBuff:
                return;
                break;
            case EventEnum.RandomItem:
                return;
                break;
        }

        
    }


    
    private void ChamarEventoUnidadeAleatoria(EventData eventData)
    {

    }
    private void ChamarEventoUnidadeEspecifica(EventData eventData)
    {

    }
    private void ChamarEventoBuffParty(EventData evento)
    {

    }



}
