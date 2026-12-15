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

    [Header("Referencias")]
    public List<UnitData> unidades;
    public StatusModifier modifierBuff;
    public List<ItemData> item;

}
