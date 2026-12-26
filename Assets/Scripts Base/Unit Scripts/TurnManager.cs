using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance;
    public InitiativeManager initiativeManager;
    public UnitUi unitUi;
    public UnitManager unitManager;


    public List<Unidade> unidadesPlayer = new();
    public List<Unidade> unidadesInimigos = new();
    public Unidade unidadeAtual {get; private set;}
    public EstadoDoCombate estadoAtual;
    private int turnoAtualId;
    private bool turnoFinalizado;


    public void Awake()
    {
        Instance = this;
        unitUi = FindAnyObjectByType<UnitUi>();
        unitManager = FindAnyObjectByType<UnitManager>();
        initiativeManager = FindAnyObjectByType<InitiativeManager>();
        Debug.Log(unitManager);
        SetEstado(EstadoDoCombate.Runnig);
        




    }

    public void SetEstado(EstadoDoCombate newEstado)
    {
        estadoAtual = newEstado;
    }

    public void CarregarUiDeUnidades()
    {
      unitUi.Inicializar(unidadesPlayer);  
    }


    public void RegistrarUnidade(Unidade unidade)
    {
        if (unidade == null) return;

        if (unidade.unitData.Team == Team.Player)
        {
            if (!unidadesPlayer.Contains(unidade))
            {
                unidadesPlayer.Add(unidade);
            }
        }
        else
        {
            if (!unidadesInimigos.Contains(unidade))
            {
                unidadesInimigos.Add(unidade);
            }
        }

        unidade.OnMorreu -= UnidadeMorreu;
        unidade.OnMorreu += UnidadeMorreu;
    }



    private void UnidadeMorreu(Unidade unidade)
    {
        Debug.Log($"A unidade {unidade.unitData.nome} morreu!");

        if (unidade.indicadorSelecao != null)
            unidade.indicadorSelecao.SetActive(false);

        if (unidade.unitData.Team == Team.Inimigos)
            RunManager.Instance.Dados.inimigosDerrotados++;

        VerificarFimDeJogo();

        if (unidade == unidadeAtual)
        {
            if (estadoAtual == EstadoDoCombate.Finished)
                return;

            int idTurno = turnoAtualId;

            StopAllCoroutines();

            FinalizarTurnoDaUnidade(idTurno);
        }
    }

    public void IniciarCombate()
    {
        List<Unidade> todasUnidades = new();

        
        todasUnidades.AddRange(unidadesPlayer);
        todasUnidades.AddRange(unidadesInimigos);

        if (todasUnidades.Count <= 0)
        {
            Debug.Log("Não há unidades para iniciar o combate.");
            return;
        }

        initiativeManager.ConstruirFila(todasUnidades);

        Unidade primeira = initiativeManager.GetUnidadeAtual();

        IniciarTurno(primeira);

    }

    public void IniciarTurno(Unidade unidade)
    {
        turnoAtualId++;
        Debug.Log($"Turno: {turnoAtualId}");
        turnoFinalizado = false;


        if (unidade == null || unidade.EstaMorta)
        {
            FinalizarTurnoDaUnidade(turnoAtualId);
            return;
        }

        unidadeAtual = unidade;

        unidade.NovoTurno();

        
        initiativeManager.DispararInicioTurno(unidade);

        if (unidade.EstaMorta)
        {
            FinalizarTurnoDaUnidade(turnoAtualId);
            return;
        }

        if (unidade.unitData.Team == Team.Player)
        {
            unitManager.LimparSelecao();
            unitManager.Selecionar(unidade);
        }
        else
        {
            unitManager.LimparSelecao();
            StartCoroutine(ExecutarTurnoInimigo(unidade));
        }
    }


    private void FinalizarTurnoDaUnidade(int idTurno)
    {
        if (idTurno != turnoAtualId || turnoFinalizado)
            return;

        if (estadoAtual == EstadoDoCombate.Finished)
            return;

        turnoFinalizado = true;

        if (unidadeAtual == null)
        {
            Debug.Log("Unidade com turno a ser finalizado está nulo");
            return;
        }

        unidadeAtual.SetEstado(EstadoUnidade.FinalizouTurno);

        Unidade proxima = initiativeManager.ProximaUnidade();

        if (proxima == null)
        {
            VerificarFimDeJogo();
            return;
        }

        IniciarTurno(proxima);
    }

    public void VerificarFimDoTurno()
    {
        FinalizarTurnoDaUnidade(turnoAtualId);
    }

    public void VerificarFimDeJogo()
    {
        bool existePlayerVivo = unidadesPlayer.Exists(u => !u.EstaMorta);
        bool existeInimigoVivo = unidadesInimigos.Exists(u => !u.EstaMorta);


        if (!existePlayerVivo)
        {
            Debug.Log("Derrota!");
            SetEstado(EstadoDoCombate.Finished);
            ActionMenu.Instance.ConfigurarTelaDeResultado(Team.Inimigos);

            
            
        }
        else if (!existeInimigoVivo)
        {
            Debug.Log("Vitoria!");

            SetEstado(EstadoDoCombate.Finished);

            CombatManager.Instance.RegistrarVitoria();

            ActionMenu.Instance.ConfigurarTelaDeResultado(Team.Player);
        }
    }

    private IEnumerator ExecutarTurnoInimigo(Unidade unidade)
    {
        int idTurno = turnoAtualId;

        if (unidade == null || unidade.EstaMorta)
        {
            FinalizarTurnoDaUnidade(idTurno);
            yield break;
        }

        EnemyIA ia = unidade.GetComponent<EnemyIA>();

        if (ia == null)
        {
            FinalizarTurnoDaUnidade(idTurno);
            yield break;
        }

        yield return new WaitForSeconds(0.5f);

        
        if (idTurno != turnoAtualId || unidade == null || unidade.EstaMorta)
            yield break;

        if (unidade.indicadorSelecao != null)
            unidade.indicadorSelecao.SetActive(true);

        yield return new WaitForSeconds(1f);

        if (idTurno != turnoAtualId || unidade == null || unidade.EstaMorta)
            yield break;

        yield return ia.ExecutarTurno();

        if (idTurno != turnoAtualId)
            yield break;

        if (unidade != null && unidade.indicadorSelecao != null)
            unidade.indicadorSelecao.SetActive(false);

        FinalizarTurnoDaUnidade(idTurno);
    }

    public bool UnidadeValida(Unidade unidade)
    {
        return unidade != null && !unidade.EstaMorta && unidade == unidadeAtual && unidade.unitData.Team == Team.Player;
    }

    public void ConcluirCombate(EventData evento)
    {
        RunManager.Instance.Dados.energy += evento.energiaRecebida;
    }


    private void OnDestroy()
    {
        foreach (Unidade unidade in unidadesPlayer)
        {
            if (unidade != null)
            {
                unidade.OnMorreu -= UnidadeMorreu;
            }
        }

        foreach (Unidade unidade in unidadesInimigos)
        {
            if (unidade != null)
            {
                unidade.OnMorreu -= UnidadeMorreu;
            }
        }
        if (Instance == this)
        {
            Instance = null;
        }
    }



}

    
 


