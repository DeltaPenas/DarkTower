
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class EventCard : MonoBehaviour
{

    [Header("Informações")]
    public Image iconeEvento;
    public TextMeshProUGUI tituloEvento;
    public TextMeshProUGUI descriçaoEvento;
    public TextMeshProUGUI energyEvento;
    public EventUIManager eventManagerUI;


    [Header("Evento")]
    public EventData eventoArmazenado;

    public void Awake()
    {
        eventManagerUI = GetComponentInParent<EventUIManager>();
    }

    public void ChamarEvento()
    {
        if(eventoArmazenado != null)
        {
            eventManagerUI.IniciarEvento(eventoArmazenado);
            if(eventoArmazenado.tipoDeEvento != EventEnum.Boss || eventoArmazenado.tipoDeEvento != EventEnum.CombatHard || 
                eventoArmazenado.tipoDeEvento != EventEnum.CombatNormal || eventoArmazenado.tipoDeEvento != EventEnum.Store)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogError("Evento não incializado ou não encontrado, verificar se ele foi passado de forma correta no ConfigurarCarta()");
        }
        
    }


    public void ConfigurarCarta(EventData evento)
    {
        if (evento == null) return;
        eventoArmazenado = evento;

        if (evento.tipoDeEvento == EventEnum.CombatNormal || evento.tipoDeEvento == EventEnum.CombatHard || evento.tipoDeEvento == EventEnum.Boss)
        {
            iconeEvento.sprite = evento.icone;
            tituloEvento.text = evento.nomeDoEvento;
            descriçaoEvento.text = evento.descriçãoDoEvento;
            energyEvento.text = $"+ {evento.combat.energia} Energy";
            

        }
        else if (evento.tipoDeEvento == EventEnum.Store)
        {
            iconeEvento.sprite = evento.icone;
            tituloEvento.text = evento.nomeDoEvento;
            descriçaoEvento.text = evento.descriçãoDoEvento;
            energyEvento.text = "";
        }
        else
        {
            iconeEvento.sprite = evento.icone;
            tituloEvento.text = evento.nomeDoEvento;
            descriçaoEvento.text = evento.descriçãoDoEvento;
            energyEvento.text = $"- {evento.custoEnergia} Energy";
        }
    }

   
}