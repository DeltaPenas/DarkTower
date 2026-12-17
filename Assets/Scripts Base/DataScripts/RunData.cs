using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class RunData
{
    public int inimigosDerrotados;
    public int qtdInimigos;
    public int qtdPartidas;
    public List<UnitData> unidadesVivas = new();
    public List<ItemData> inventarioSalvo = new();
    public List<EventBuff> eventBuffs = new();
    public bool equipeInicializada;
    public int coins;
    public int energy;

    public CombatData combateAtual;
    public int combatesConcluidos;

    public RunData()
    {
        qtdInimigos = 1;
        qtdPartidas = 1;
        equipeInicializada = false;
        
    }
}
