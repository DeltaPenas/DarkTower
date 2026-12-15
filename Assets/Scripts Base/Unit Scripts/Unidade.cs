using System.Collections;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using System;
using Unity.VisualScripting;
using UnityEditor.PackageManager;

public class Unidade : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] public GameObject indicadorSelecao;
    [SerializeField] public UnitManager unitManager;
    [SerializeField] public GameObject indicadorDeBloqueio;
    [SerializeField] public VidaUnidade vidaUnidade;
    [SerializeField] public RecursosUnidade recursosUnidade;
    [SerializeField] public SpritePisca spritePisca;
    [SerializeField] public SpriteRenderer spriteRenderer;
    public UnitData unitData;
    private ConditionVisual conditionVisual;
    public event Action<Unidade> OnMorreu;
    

    [Header("Status")]
    public UnitStatus currentStatus;
    [Header("Ataques")]
    public List<AttackData> Ataques => unitData.ataques; 

    [Header("Infos")]

    public EstadoUnidade Estado;
    public List<StatusModifier> modificadores = new();
    public List<BattleConditions> condicoes = new();
    public bool Bloqueando = false;
    public Tile TileAtual {get; private set;}
    public bool EstaMovendo { get; private set; }
    public bool EstaMorta;
    public bool PodeMover = true;
    public bool PodeAgir = true;
    public bool PodeCurar = true;
    public bool jaAtacou = false;
    [SerializeField] private float velocidadeMovimento = 4f;
    public Vector2Int GridPosition => TileAtual.GridPosition;


    public void Awake()
    {
        unitManager = FindAnyObjectByType<UnitManager>();
        spritePisca = GetComponent<SpritePisca>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        vidaUnidade = GetComponent<VidaUnidade>();
        recursosUnidade = GetComponent<RecursosUnidade>();
        conditionVisual = GetComponent<ConditionVisual>();
        currentStatus = unitData.statusBase.Clone();
        

    }

    public void Spawn(Tile tile)
    {
        TileAtual = tile;

        tile.DefinirUnidade(this);
        
        

        transform.position = tile.transform.position;

    }

    void VerificarStatusAtual()
    {
        Debug.Log("Status atual: " + GetAtaqueAtual() +  " Status Base: " +  currentStatus.ataque);
    }

    public void Selecionar()
    {
        indicadorSelecao.SetActive(true);
        SetEstado(EstadoUnidade.Selecionada);
        Debug.Log($"Unidade Selecionada:{this}");
    }

    public void Deselecionar()
    {
        indicadorSelecao.SetActive(false);
        if(Estado == EstadoUnidade.Selecionada)
        {
            SetEstado(EstadoUnidade.Disponivel);
        }
        
    }
    public void Mover(List<Tile> caminho)
    {
        StartCoroutine(MoverCoroutine(caminho));
    }
    public IEnumerator MoverCoroutine(List<Tile> caminho)
    {
        EstaMovendo = true;
        unitManager.unidadeEmMovimento = true;
        ActionMenu.Instance.EsconderTudo();
        

            foreach (Tile tile in caminho)
            {
                TileAtual.RemoverUnidade();
                yield return MoverPara(tile);

                TileAtual = tile;
                TileAtual.DefinirUnidade(this);
            }

        EstaMovendo = false;
        unitManager.unidadeEmMovimento = false;
        if(unitData.Team == Team.Player)
        {
            ActionMenu.Instance.FecharPainelDeMovimento();
            ActionMenu.Instance.MostrarMenuPrincipal();
            ActionMenu.Instance.DesabilitarButtonMove();
        }
        
    }

    private IEnumerator MoverPara(Tile tile)
    {
        Vector3 inicio = transform.position;
        Vector3 fim = tile.transform.position;

        float tempo = 0f;
        
        while(tempo < 1)
        {
            tempo += Time.deltaTime * velocidadeMovimento;
            transform.position = Vector3.Lerp(inicio, fim, tempo);
            yield return null;
        }
        transform.position = fim;
    }



    public virtual void Bloquear()
    {
        Bloqueando = true;
        indicadorDeBloqueio.SetActive(true);
    }
    public virtual void Desbloquear()
    {
        Bloqueando = false;
        indicadorDeBloqueio.SetActive(false);
    }


    public void SetEstado(EstadoUnidade estado)
    {
        Estado = estado;
    }

    public virtual void ReceberDano(float dano)
    {
      
    }
    public virtual void Colapsar(float dano)
    {
        
    }

    public virtual void ReceberCura(float cura)
    {
        
    }

    public virtual void PerderMana(float dano)
    {
      
    }
    public virtual void GanharMana(float cura)
    {
        
    }
    

    public float ModificadorElemento(ElementData elemento)
{
    if (unitData.resistencias.Contains(elemento))
        return 0.5f;

    if (unitData.fraquezas.Contains(elemento))
        return 1.5f;

    return 1f;
}

    public void NovoTurno()
    {
        if (EstaMorta) return;

        PodeAgir = true;
        PodeMover = true;
        PodeCurar = true;

        Desbloquear();

        AtualizarCondicoes();

        // Morreu por condição? Encerra aqui.
        if (EstaMorta)
            return;

        AtualizarModificações();

        Estado = EstadoUnidade.Disponivel;
    }
    public void ResetarUnidade()
    {
        if (EstaMorta) return;

        PodeAgir = true;
        PodeMover = true;
        PodeCurar = true;

        Desbloquear();
        Deselecionar();
        LimparCondicoes();
        LimparModificações();



    }

    public virtual void Morrer()
    {
        if (EstaMorta)
            return;

        EstaMorta = true;
        SetEstado(EstadoUnidade.Morta);
        OnMorreu?.Invoke(this);
        DesabilitarVisual();
        LimparCondicoes();
        LimparModificações();

    }


    public void DesabilitarVisual()
    {
        Color transparencia = spriteRenderer.color;
        transparencia.a = 0.3f;
        spriteRenderer.color = transparencia;
    }
    public void HabilitarVisual()
    {
        Color normal = spriteRenderer.color;
        normal.a = 1f;
        spriteRenderer.color = normal;
    }
    //Toda Parte De Modificadores

    public float GetAtaqueAtual()
    {
        float ataqueAtual = currentStatus.ataque;

        foreach(StatusModifier modificador in modificadores)
        {
           
            if(modificador.atributo != UnitStatus.StatsType.ataque)continue;

            
            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    ataqueAtual += modificador.valor;
                    break;

                case TipoModificador.porcentagem:
                    ataqueAtual *= 1 + modificador.valor;
                    break;
            }
        }

        if(RunManager.Instance != null)
        {
           foreach(EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.ataque) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        ataqueAtual += eventBuff.valor;
                        break;

                    case TipoModificador.porcentagem:
                        ataqueAtual *= 1 + eventBuff.valor;
                        break;
                }
           }

        }


    return ataqueAtual;
    }

    public float GetAgilidadeAtual()
    {
        float agilidadeAtual = currentStatus.agilidade;

        foreach(StatusModifier modificador in modificadores)
        {
            if(modificador.atributo != UnitStatus.StatsType.agilidade) continue;

            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    agilidadeAtual += modificador.valor;
                    break;

                case TipoModificador.porcentagem:
                    agilidadeAtual *= 1 + modificador.valor;
                    break;
            }
        }
    
        if (RunManager.Instance != null)
        {
            if (RunManager.Instance.Dados == null)
            {
                Debug.Log("não encotrou nenhum dado de run");
            }
            foreach (EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.agilidade) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        agilidadeAtual += eventBuff.valor;
                        break;

                    case TipoModificador.porcentagem:
                        agilidadeAtual *= 1 + eventBuff.valor;
                        break;
                }
            }

        }
    

        return agilidadeAtual;
    }



    public float GetDefesaAtual()
    {
        float defesaAtual = currentStatus.defesa;

        foreach (StatusModifier modificador in modificadores)
        {
            if(modificador.atributo != UnitStatus.StatsType.defesa) continue;

            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    defesaAtual += modificador.valor;
                    break;

                case TipoModificador.porcentagem:
                    defesaAtual *= 1 + modificador.valor;
                    break;
            }
        }

        if (RunManager.Instance != null)
        {
            foreach (EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.defesa) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        defesaAtual += eventBuff.valor;
                        break;

                    case TipoModificador.porcentagem:
                        defesaAtual *= 1 + eventBuff.valor;
                        break;
                }
            }

        }


        return defesaAtual;
        
    }
    public float GetVidaMaximaAtual()
    {
       float vidaMaximaAtual = currentStatus.vida;

       foreach (StatusModifier modificador in modificadores)
        {
            if(modificador.atributo != UnitStatus.StatsType.vida) continue;

            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    vidaMaximaAtual += modificador.valor;
                    break;

                case TipoModificador.porcentagem:
                    vidaMaximaAtual *= 1 + modificador.valor;
                    break;
            }
       }

        if (RunManager.Instance != null)
        {
            foreach (EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.vida) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        vidaMaximaAtual += eventBuff.valor;
                        break;

                    case TipoModificador.porcentagem:
                        vidaMaximaAtual *= 1 + eventBuff.valor;
                        break;
                }
            }

        }


        return vidaMaximaAtual; 
    }

    public float GetVidaAtual()
    {
        return vidaUnidade.vidaAtual;
    }

    public float GetManaAtual()
    {
       float manaMaximaAtual = currentStatus.mana;

       foreach (StatusModifier modificador in modificadores)
        {
            if(modificador.atributo != UnitStatus.StatsType.mana) continue;

            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    manaMaximaAtual += modificador.valor;
                    break;
                case TipoModificador.porcentagem:
                    manaMaximaAtual *= 1 + modificador.valor;
                    break;
            }
        }
        if (RunManager.Instance != null)
        {
            foreach (EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.mana) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        manaMaximaAtual += eventBuff.valor;
                        break;
                    case TipoModificador.porcentagem:
                        manaMaximaAtual *= 1 + eventBuff.valor;
                        break;
                }
            }
        }

        return manaMaximaAtual;
    }
    public int GetMovimentoAtual()
    {
        int movimentoAtual = currentStatus.movimento;
        foreach (StatusModifier modificador in modificadores)
        {
            if(modificador.atributo != UnitStatus.StatsType.movimento) continue;

            switch(modificador.tipoModificador)
            {
                case TipoModificador.flat:
                    movimentoAtual += (int)modificador.valor;
                    break;
                case TipoModificador.porcentagem:
                    movimentoAtual *= (int)(1 + modificador.valor);
                    break;
            }
        }

        if (RunManager.Instance != null)
        {
            foreach (EventBuff eventBuff in RunManager.Instance.Dados.eventBuffs)
            {
                if (eventBuff.atributo != UnitStatus.StatsType.movimento) continue;

                switch (eventBuff.tipoModificador)
                {
                    case TipoModificador.flat:
                        movimentoAtual += (int)eventBuff.valor;
                        break;

                    case TipoModificador.porcentagem:
                        movimentoAtual *= 1 + (int)eventBuff.valor;
                        break;
                }
            }

        }

        return movimentoAtual;
    }


    public void AdicionarModificação(StatusModifier mod)
    {
        StatusModifier existente = modificadores.Find(c => c.nome == mod.nome);
        if(existente != null)
        {
            existente.duracao += mod.duracao;
            return;
        }
        modificadores.Add(mod);
    }

    public void AdicionarCondição(BattleConditions cond)
    {
        BattleConditions existente = condicoes.Find(c => c.data.nome == cond.data.nome);

        if(existente != null)
        {
            existente.duração += cond.duração;
            existente.ValorEfeito += cond.ValorEfeito/2;
            return;
        }
        condicoes.Add(cond);
        cond.AoAplicar(this);
        conditionVisual.AdicionarVisual(cond.data);
    }


    private void RemoverModificacao(int indice)
    {
        Debug.Log($"A modificação {modificadores[indice]} acabou");
        modificadores.RemoveAt(indice);
    }
    public void RemoverCondição(int indice)
    {
        Debug.Log($"Condição {condicoes[indice]}a acabou");
        condicoes[indice].AoRemover(this);
        conditionVisual.RemoverVisual(condicoes[indice].data);
        condicoes.RemoveAt(indice);
    }

    public void AtualizarModificações()
    {
        for (int i = modificadores.Count - 1; i >= 0; i--)
        {
            modificadores[i].duracao--;

            if (modificadores[i].duracao <= 0)
            {
                RemoverModificacao(i);
            }
        }
    }
    public void LimparModificações()
    {
        modificadores.Clear();
    }

    public void AtualizarCondicoes()
    {
        for (int i = condicoes.Count - 1; i >= 0; i--)
        {
            condicoes[i].duração--;
            condicoes[i].InicioDoTurno(this);

            if (EstaMorta)
                return;

            if (condicoes[i].duração <= 0)
            {
                RemoverCondição(i);
            }
        }
    }

    public void LimparCondicoes()
    {
       for(int i = 0; i < condicoes.Count; i++)
        {
            RemoverCondição(i);
        }

    }


    public string GetTextoModificadores()
    {
        if(modificadores.Count == 0) return "nenhum";

        string texto = "";

        foreach (StatusModifier mod in modificadores)
        {
            texto += $"Mod:{ mod.nome} turnos:{mod.duracao} -  ";
        }
        return texto;
        
    }

    public string GetTextoCondições()
    {
        if(condicoes.Count == 0) return "nenhum";

        string texto = "";

        foreach (BattleConditions cond in condicoes)
        {
            texto += $"Mod:{ cond.data.nome} turnos:{cond.duração}, valor:{cond.ValorEfeito} - ";
        }
        return texto;
    }
}
