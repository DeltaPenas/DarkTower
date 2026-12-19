using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Event/Event Data")]
public class EventData : ScriptableObject
{
    [Header("Informações")]

    public string nomeDoEvento;
    public EventEnum tipoDeEvento;
    public string descriçãoDoEvento;
    public Sprite icone;
    public EventRarityEnum raridade;


    [Header("Energia")]
    public int custoEnergia;
    public int energiaRecebida;

    [Header("Referencias")]
    public List<UnitData> unidades;
    public StatusModifier modifierBuff;
    public List<ItemData> item;

    [Header("EventBuff Info (Caso seja do tipo Buff)")]
    public string nomeBuff;
    public UnitStatus.StatsType atributoBuff;
    public TipoStatus statusBuff;
    public TipoModificador tipoModificadorBuff;
    public float valorBuff;

    [Header("Referencia caso seja combate")]
    public CombatData combat;

    public EventCard cartaAlocada;

}
