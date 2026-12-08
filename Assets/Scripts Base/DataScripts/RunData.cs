using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class RunData
{
    public int inimigosDerrotados;
    public int qtdInimigos;
    public int qtdPartidas;
    public List<Unidade> unidades;
    
    public RunData()
    {
        qtdInimigos = 1;
        qtdPartidas = 1;
    }
}
