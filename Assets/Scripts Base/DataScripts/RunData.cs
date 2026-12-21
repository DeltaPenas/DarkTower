using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class RunData
{
    public int inimigosDerrotados;
    public int qtdInimigos;
    public List<UnitData> unidadesVivas = new();
    public List<ItemData> inventarioSalvo = new();
    public bool equipeInicializada;
    public int coins;
    public int energy;
    public List<EventBuff> eventBuffs = new();
    public CombatData combateAtual;
    public int combatesConcluidos;
    public Inventario Inventario { get; private set; }

    public RunData()
    {
        Inventario = new Inventario();
        equipeInicializada = false;
        qtdInimigos = 1;
        
    }
}
