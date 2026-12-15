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
    public List<EventBuff> eventBuffs;
    public bool equipeInicializada;

    public RunData()
    {
        qtdInimigos = 1;
        qtdPartidas = 1;
        equipeInicializada = false;
        eventBuffs.Clear();
    }
}
