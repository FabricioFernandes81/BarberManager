
import {
    useCallback,
    useEffect,
    useMemo,
    useState
} from "react";

import { useNavigate } from "react-router-dom";
import AgendaService from "../../../services/admin/AgendaService";
import { useAdminPermissions } from "../../../hooks/useAdminPermissions";

import "./AgendaPage.css";

const STATUS = {
    1: "Pendente",
    2: "Confirmado",
    3: "Em atendimento",
    4: "Concluído",
    5: "Cancelado",
    6: "Não compareceu"
};

const TIME_ZONE = "America/Sao_Paulo";

const HORA_INICIAL_PADRAO = 7;
const HORA_FINAL_PADRAO = 22;
const ALTURA_HORA = 64;
const ALTURA_MINIMA_CARTAO = 112;

function obterDataLocal(data = new Date()) {
    const ano = data.getFullYear();
    const mes = String(data.getMonth() + 1).padStart(2, "0");
    const dia = String(data.getDate()).padStart(2, "0");

    return `${ano}-${mes}-${dia}`;
}

function formatarData(data) {
    if (!data) return "--";

    const [ano, mes, dia] = data.split("-");
    return `${dia}/${mes}/${ano}`;
}

function obterDataISOEmFuso(data) {
    const partes = new Intl.DateTimeFormat("en-US", {
        timeZone: TIME_ZONE,
        year: "numeric",
        month: "2-digit",
        day: "2-digit"
    }).formatToParts(new Date(data));

    const ano = partes.find(p => p.type === "year").value;
    const mes = partes.find(p => p.type === "month").value;
    const dia = partes.find(p => p.type === "day").value;

    return `${ano}-${mes}-${dia}`;
}

function obterPartesData(data) {
    const partes = new Intl.DateTimeFormat("en-US", {
        timeZone: TIME_ZONE,
        hour: "2-digit",
        minute: "2-digit",
        hourCycle: "h23"
    }).formatToParts(new Date(data));

    return {
        hora: Number(partes.find(p => p.type === "hour").value),
        minuto: Number(partes.find(p => p.type === "minute").value)
    };
}

function obterMinutos(data) {
    const partes = obterPartesData(data);

    return partes.hora * 60 + partes.minuto;
}

function formatarHora(data) {
    if (!data) return "--";

    return new Intl.DateTimeFormat("pt-BR", {
        hour: "2-digit",
        minute: "2-digit",
        timeZone: TIME_ZONE
    }).format(new Date(data));
}

function formatarDiaSemana(data) {
    return new Intl.DateTimeFormat("pt-BR", {
        weekday: "short",
        timeZone: TIME_ZONE
    })
        .format(new Date(`${data}T12:00:00`))
        .replace(".", "")
        .toUpperCase();
}

function obterStatus(status) {
    return STATUS[status] || "Indefinido";
}

function obterClasseStatus(status) {
    return `agenda-status status-${status}`;
}

// --------------------------------------------------
// CÁLCULO DO PERÍODO SEMANAL
// --------------------------------------------------

function adicionarDias(data, quantidade) {
    const resultado = new Date(`${data}T12:00:00`);

    resultado.setDate(resultado.getDate() + quantidade);

    return obterDataLocal(resultado);
}

function obterInicioSemana(data) {
    const referencia = new Date(`${data}T12:00:00`);

    const diaSemana = referencia.getDay();

    const diferenca = diaSemana === 0
        ? -6
        : 1 - diaSemana;

    referencia.setDate(referencia.getDate() + diferenca);

    return obterDataLocal(referencia);
}

function obterPeriodoSemana(data) {
    const inicio = obterInicioSemana(data);

    return {
        inicio,
        fim: adicionarDias(inicio, 6)
    };
}

function obterPeriodoMes(data) {
    const [ano, mes] = data.split("-").map(Number);

    const inicio = `${ano}-${String(mes).padStart(2, "0")}-01`;
    const ultimoDia = new Date(ano, mes, 0).getDate();

    const fim =
        `${ano}-${String(mes).padStart(2, "0")}-${String(ultimoDia).padStart(2, "0")}`;

    return { inicio, fim };
}

function obterDiasMes(data) {
    const { inicio, fim } = obterPeriodoMes(data);

    const primeiroDiaSemana =
        new Date(`${inicio}T12:00:00`).getDay();

    // Segunda-feira é a primeira coluna.
    const deslocamento = primeiroDiaSemana === 0
        ? 6
        : primeiroDiaSemana - 1;

    const totalDias = Number(fim.substring(8, 10));

    const celulas = Array(deslocamento).fill(null);

    for (let dia = 0; dia < totalDias; dia++) {
        celulas.push(adicionarDias(inicio, dia));
    }

    while (celulas.length % 7 !== 0) {
        celulas.push(null);
    }

    return celulas;
}


function obterDiasSemana(data) {
    const { inicio } = obterPeriodoSemana(data);

    return Array.from({ length: 7 }, (_, indice) => {
        const dataDia = adicionarDias(inicio, indice);

        return {
            data: dataDia,
            dia: formatarDiaSemana(dataDia),
            numero: dataDia.substring(8, 10),
            dataFormatada: formatarData(dataDia)
        };
    });
}

// --------------------------------------------------
// AGRUPAMENTO POR PROFISSIONAL
// --------------------------------------------------

function agruparPorProfissional(agendamentos) {
    const grupos = {};

    agendamentos.forEach(item => {
        const chave = item.profissionalId || item.nomeProfissional;
        const nome = item.nomeProfissional || "Profissional";

        if (!grupos[chave]) {
            grupos[chave] = {
                id: chave,
                nome,
                itens: []
            };
        }

        grupos[chave].itens.push(item);
    });

    return Object.values(grupos)
        .map(grupo => ({
            ...grupo,
            itens: grupo.itens.sort(
                (a, b) =>
                    obterMinutos(a.dataHoraInicio) -
                    obterMinutos(b.dataHoraInicio)
            )
        }))
        .sort((a, b) => a.nome.localeCompare(b.nome));
}

// --------------------------------------------------
// AGRUPAMENTO SEMANAL POR DATA
// --------------------------------------------------

function agruparPorDia(agendamentos) {
    const grupos = {};

    agendamentos.forEach(item => {
        const data = obterDataISOEmFuso(item.dataHoraInicio);

        if (!grupos[data]) {
            grupos[data] = [];
        }

        grupos[data].push(item);
    });

    Object.values(grupos).forEach(itens => {
        itens.sort(
            (a, b) =>
                new Date(a.dataHoraInicio) -
                new Date(b.dataHoraInicio)
        );
    });

    return grupos;
}

// --------------------------------------------------
// INTERVALO DA TIMELINE DIÁRIA
// --------------------------------------------------

function obterIntervaloTimeline(profissionais) {
    const todos = profissionais.flatMap(p => p.itens);

    if (!todos.length) {
        return {
            inicio: HORA_INICIAL_PADRAO,
            fim: HORA_FINAL_PADRAO
        };
    }

    const menores = todos.map(a =>
        obterMinutos(a.dataHoraInicio)
    );

    const maiores = todos.map(a =>
        obterMinutos(a.dataHoraFim)
    );

    const menorHora = Math.floor(Math.min(...menores) / 60);
    const maiorHora = Math.ceil(Math.max(...maiores) / 60);

    return {
        inicio: Math.max(0, Math.min(HORA_INICIAL_PADRAO, menorHora)),
        fim: Math.min(24, Math.max(HORA_FINAL_PADRAO, maiorHora))
    };
}

// --------------------------------------------------
// DISTRIBUIÇÃO DOS CARTÕES NA TIMELINE
// --------------------------------------------------

function distribuirAgendamentos(itens, horaInicial, horaFinal) {
    const inicioDia = horaInicial * 60;
    const fimDia = horaFinal * 60;

    const eventos = itens
        .map(item => {
            const inicioReal = obterMinutos(item.dataHoraInicio);
            const fimReal = obterMinutos(item.dataHoraFim);

            const inicio = Math.max(inicioReal, inicioDia);

            const fim = Math.min(
                Math.max(fimReal, inicioReal + 15),
                fimDia
            );

            const duracao = fim - inicio;

            const top =
                (inicio - inicioDia) / 60 * ALTURA_HORA;

            const height = Math.max(
                duracao / 60 * ALTURA_HORA,
                ALTURA_MINIMA_CARTAO
            );

            return {
                item,
                inicio,
                fim,
                top,
                height,
                fimVisual: top + height
            };
        })
        .filter(evento => evento.fim > evento.inicio)
        .sort((a, b) =>
            a.top - b.top || b.fimVisual - a.fimVisual
        );

    const faixas = [];

    eventos.forEach(evento => {
        const faixaDisponivel = faixas.findIndex(
            fimVisualAnterior =>
                fimVisualAnterior <= evento.top
        );

        if (faixaDisponivel === -1) {
            evento.faixa = faixas.length;
            faixas.push(evento.fimVisual);
        } else {
            evento.faixa = faixaDisponivel;
            faixas[faixaDisponivel] = evento.fimVisual;
        }
    });

    const totalFaixas = Math.max(faixas.length, 1);
    const larguraFaixa = 100 / totalFaixas;

    return eventos.map(evento => ({
        ...evento,
        width: larguraFaixa,
        left: evento.faixa * larguraFaixa
    }));
}

// --------------------------------------------------
// COMPONENTE PRINCIPAL
// --------------------------------------------------

function AgendaPage() {
    const { hasRole } = useAdminPermissions();

    const ehAdministrador = hasRole("AdministradorBarber");
    const ehBarbeiro = hasRole("Barbeiro");

    const [dataSelecionada, setDataSelecionada] = useState(
        obterDataLocal()
    );

    const [visualizacao, setVisualizacao] = useState("diaria");

    const [statusSelecionado, setStatusSelecionado] = useState("");

    const [agendamentos, setAgendamentos] = useState([]);

    const [carregando, setCarregando] = useState(false);
    const [erro, setErro] = useState("");const navigate = useNavigate();
    // --------------------------------------------------
    // CONSULTA DA AGENDA
    // --------------------------------------------------

    const carregarAgenda = useCallback(async () => {
        setCarregando(true);
        setErro("");

        try {
            const periodo = visualizacao === "semanal"
    ? obterPeriodoSemana(dataSelecionada)
    : visualizacao === "mensal"
        ? obterPeriodoMes(dataSelecionada)
        : {
            inicio: dataSelecionada,
            fim: dataSelecionada
        };

            let pagina = 1;
            let totalPaginas = 1;

            let todosAgendamentos = [];

            while (pagina <= totalPaginas) {
                const resultado =
                    await AgendaService.obterAgendaPeriodo({
                        inicio: periodo.inicio,
                        fim: periodo.fim,
                        pageNumber: pagina,
                        pageSize: 100,
                        status: statusSelecionado || null
                    });

                todosAgendamentos = [
                    ...todosAgendamentos,
                    ...(resultado.itens || [])
                ];

                totalPaginas = resultado.totalPaginas || 0;

                pagina++;
            }

            setAgendamentos(todosAgendamentos);
        } catch (error) {
            setAgendamentos([]);

            setErro(
                error.message ||
                "Não foi possível carregar a agenda."
            );
        } finally {
            setCarregando(false);
        }
    }, [
        dataSelecionada,
        statusSelecionado,
        visualizacao
    ]);

    useEffect(() => {
        carregarAgenda();
    }, [carregarAgenda]);

    // --------------------------------------------------
    // DADOS DERIVADOS
    // --------------------------------------------------

    function abrirNovoAgendamento() {
    navigate("/admin/agenda/novo");
}

function abrirDetalhesAgendamento(agendamentoId) {
    if (!agendamentoId) return;

    navigate(`/admin/agenda/${agendamentoId}`);
}

    const profissionais = useMemo(
        () => agruparPorProfissional(agendamentos),
        [agendamentos]
    );

    const intervalo = useMemo(
        () => obterIntervaloTimeline(profissionais),
        [profissionais]
    );

    const diasSemana = useMemo(
        () => obterDiasSemana(dataSelecionada),
        [dataSelecionada]
    );
    const diasMes = useMemo(
    () => obterDiasMes(dataSelecionada),
    [dataSelecionada]
);

    const agendamentosPorDia = useMemo(
        () => agruparPorDia(agendamentos),
        [agendamentos]
    );

    const horas = Array.from(
        { length: intervalo.fim - intervalo.inicio },
        (_, index) => intervalo.inicio + index
    );

    const alturaTimeline =
        (intervalo.fim - intervalo.inicio) * ALTURA_HORA;

const periodoExibido = visualizacao === "semanal"
    ? obterPeriodoSemana(dataSelecionada)
    : visualizacao === "mensal"
        ? obterPeriodoMes(dataSelecionada)
        : {
            inicio: dataSelecionada,
            fim: dataSelecionada
        };

    // --------------------------------------------------
    // NAVEGAÇÃO
    // --------------------------------------------------

    function irParaHoje() {
        setDataSelecionada(obterDataLocal());
    }

    function alterarPeriodo(diferenca) {
    if (visualizacao === "mensal") {
        const [ano, mes, dia] =
            dataSelecionada.split("-").map(Number);

        const novaData = new Date(ano, mes - 1, 1, 12);

        novaData.setMonth(novaData.getMonth() + diferenca);

        const ultimoDia = new Date(
            novaData.getFullYear(),
            novaData.getMonth() + 1,
            0
        ).getDate();

        novaData.setDate(Math.min(dia, ultimoDia));

        setDataSelecionada(obterDataLocal(novaData));
        return;
    }

    const quantidadeDias = visualizacao === "semanal"
        ? diferenca * 7
        : diferenca;

    setDataSelecionada(
        adicionarDias(dataSelecionada, quantidadeDias)
    );
}

    // --------------------------------------------------
    // RENDERIZAÇÃO DA TIMELINE DIÁRIA
    // --------------------------------------------------

    function renderizarAgendaDiaria() {
        return (
            <section className="wb-agenda-timeline-scroll">
                <div className="wb-agenda-timeline">

                    <div className="wb-agenda-eixo">
                        <div className="wb-agenda-eixo-header" />

                        <div
                            className="wb-agenda-eixo-horas"
                            style={{ height: alturaTimeline }}
                        >
                            {horas.map(hora => (
                                <div
                                    className="wb-agenda-hora"
                                    key={hora}
                                    style={{
                                        top:
                                            (hora - intervalo.inicio) *
                                            ALTURA_HORA
                                    }}
                                >
                                    {String(hora).padStart(2, "0")}:00
                                </div>
                            ))}
                        </div>
                    </div>

                    {profissionais.map(profissional => {
                        const eventos = distribuirAgendamentos(
                            profissional.itens,
                            intervalo.inicio,
                            intervalo.fim
                        );

                        return (
                            <div
                                className="wb-agenda-coluna"
                                key={profissional.id}
                            >
                                <header className="wb-agenda-coluna-header">
                                    <span>{profissional.nome}</span>

                                    <small>
                                        {profissional.itens.length}
                                        {" agendamento(s)"}
                                    </small>
                                </header>

                                <div
                                    className="wb-agenda-timeline-coluna"
                                    style={{ height: alturaTimeline }}
                                >
                                    {horas.map(hora => (
                                        <div
                                            className="wb-agenda-linha-hora"
                                            key={hora}
                                            style={{
                                                top:
                                                    (hora - intervalo.inicio) *
                                                    ALTURA_HORA
                                            }}
                                        />
                                    ))}

                                    {eventos.map(evento => {
                                        const item = evento.item;

                                        return (
                                            <article
    className="wb-agenda-evento"
    key={item.id}
    style={{
        top: evento.top,
        height: evento.height,
        left: `calc(${evento.left}% + 4px)`,
        width: `calc(${evento.width}% - 8px)`
    }}
    title={`${item.nomeCliente} | ${formatarHora(item.dataHoraInicio)} - ${formatarHora(item.dataHoraFim)}`}
    onClick={() => abrirDetalhesAgendamento(item.id)}
    onKeyDown={e => {
        if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            abrirDetalhesAgendamento(item.id);
        }
    }}
    role="button"
    tabIndex={0}
    aria-label={`Ver detalhes do agendamento de ${item.nomeCliente}`}
>
                                                <div className="wb-agenda-evento-horario">
                                                    {formatarHora(item.dataHoraInicio)}
                                                    {" - "}
                                                    {formatarHora(item.dataHoraFim)}
                                                </div>

                                                <strong>
                                                    {item.nomeCliente}
                                                </strong>

                                                <span className={obterClasseStatus(item.status)}>
                                                    {obterStatus(item.status)}
                                                </span>

                                                <small>
                                                    {Number(item.valorTotal || 0)
                                                        .toLocaleString("pt-BR", {
                                                            style: "currency",
                                                            currency: "BRL"
                                                        })}
                                                </small>
                                            </article>
                                        );
                                    })}
                                </div>
                            </div>
                        );
                    })}
                </div>
            </section>
        );
    }

    // --------------------------------------------------
    // RENDERIZAÇÃO DA VISUALIZAÇÃO SEMANAL
    // --------------------------------------------------

    function renderizarAgendaSemanal() {
        return (
            <section className="wb-agenda-timeline-scroll">
                <div className="wb-agenda-semanal">

                    {diasSemana.map(dia => {
                        const itens =
                            agendamentosPorDia[dia.data] || [];

                        return (
                            <div
                                className="wb-agenda-dia"
                                key={dia.data}
                            >
                                <header className="wb-agenda-dia-header">
                                    <strong>{dia.dia}</strong>

                                    <span>{dia.numero}</span>

                                    <small>
                                        {itens.length}
                                        {" atendimento(s)"}
                                    </small>
                                </header>

                                <div className="wb-agenda-dia-itens">
                                    {itens.length === 0 ? (
                                        <span className="wb-agenda-dia-vazio">
                                            Sem atendimentos
                                        </span>
                                    ) : (
                                        itens.map(item => (
                                            <article
    className="wb-agenda-semanal-evento"
    key={item.id}
    title={`${item.nomeCliente} | ${formatarHora(item.dataHoraInicio)} - ${formatarHora(item.dataHoraFim)}`}
    onClick={() => abrirDetalhesAgendamento(item.id)}
    onKeyDown={e => {
        if (e.key === "Enter" || e.key === " ") {
            e.preventDefault();
            abrirDetalhesAgendamento(item.id);
        }
    }}
    role="button"
    tabIndex={0}
    aria-label={`Ver detalhes do agendamento de ${item.nomeCliente}`}
>
                                                <strong>
                                                    {formatarHora(item.dataHoraInicio)}
                                                    {" - "}
                                                    {formatarHora(item.dataHoraFim)}
                                                </strong>

                                                <span>
                                                    {item.nomeCliente}
                                                </span>

                                                <small>
                                                    {item.nomeProfissional || "Profissional"}
                                                </small>

                                                <span className={obterClasseStatus(item.status)}>
                                                    {obterStatus(item.status)}
                                                </span>

                                                <small>
                                                    {Number(item.valorTotal || 0)
                                                        .toLocaleString("pt-BR", {
                                                            style: "currency",
                                                            currency: "BRL"
                                                        })}
                                                </small>
                                            </article>
                                        ))
                                    )}
                                </div>
                            </div>
                        );
                    })}

                </div>
            </section>
        );
    }

    // --------------------------------------------------
// RENDERIZAÇÃO DA VISUALIZAÇÃO MENSAL
// --------------------------------------------------

function renderizarAgendaMensal() {
    const hoje = obterDataLocal();

    const [ano, mes] = dataSelecionada.split("-").map(Number);

    const nomeMes = new Intl.DateTimeFormat("pt-BR", {
        month: "long",
        year: "numeric"
    }).format(new Date(ano, mes - 1, 1, 12));

    return (
        <section className="wb-agenda-mensal-container">
            <div className="wb-agenda-mensal-cabecalho">
                <h3>{nomeMes}</h3>

                <span>
                    {agendamentos.length} agendamento(s) no mês
                </span>
            </div>

            <div className="wb-agenda-mensal">
                {[
                    "SEG",
                    "TER",
                    "QUA",
                    "QUI",
                    "SEX",
                    "SÁB",
                    "DOM"
                ].map(dia => (
                    <div
                        className="wb-agenda-mensal-semana"
                        key={dia}
                    >
                        {dia}
                    </div>
                ))}

                {diasMes.map((dia, indice) => {
                    if (!dia) {
                        return (
                            <div
                                className="wb-agenda-mensal-celula vazia"
                                key={`vazio-${indice}`}
                            />
                        );
                    }

                    const itens = agendamentosPorDia[dia] || [];

                    const selecionado = dia === dataSelecionada;
                    const ehHoje = dia === hoje;

                    return (
                        <button
                            type="button"
                            key={dia}
                            className={[
                                "wb-agenda-mensal-celula",
                                selecionado ? "selecionado" : "",
                                ehHoje ? "hoje" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => {
                                setDataSelecionada(dia);
                                setVisualizacao("diaria");
                            }}
                            aria-label={`${formatarData(dia)}, ${itens.length} agendamento(s)`}
                        >
                            <span className="wb-agenda-mensal-numero">
                                {Number(dia.substring(8, 10))}
                            </span>

                            <span className="wb-agenda-mensal-contagem">
                                {itens.length > 0
                                    ? `${itens.length} atendimento(s)`
                                    : "Sem atendimentos"}
                            </span>

                            {itens.length > 0 && (
                                <span className="wb-agenda-mensal-indicador">
                                    <span />
                                    {itens.length > 99 ? "99+" : itens.length}
                                </span>
                            )}
                        </button>
                    );
                })}
            </div>
        </section>
    );
}

    // --------------------------------------------------
    // INTERFACE
    // --------------------------------------------------

    return (
        <div className="wb-agenda">

            <header className="wb-agenda-header">
                <div>
                    <h1>Minha agenda</h1>

                    <p>
                        Acompanhe os horários e status dos atendimentos.
                    </p>
                </div>

                {(ehAdministrador || ehBarbeiro) && (
    <button
        type="button"
        className="wb-agenda-btn-novo"
        onClick={abrirNovoAgendamento}
    >
        <span className="material-symbols-rounded">
            add
        </span>
        Novo agendamento
    </button>
)}

                <button
                    type="button"
                    className="wb-agenda-atualizar"
                    onClick={carregarAgenda}
                    disabled={carregando}
                >
                    <span className="material-symbols-rounded">
                        refresh
                    </span>

                    Atualizar
                </button>
            </header>

            <section className="wb-agenda-toolbar">

                <div className="wb-agenda-toolbar-titulo">
                   <h2>
    {visualizacao === "diaria"
        ? "Agenda diária"
        : visualizacao === "semanal"
            ? "Agenda semanal"
            : "Agenda mensal"}
</h2>

<p>
    {visualizacao === "diaria"
        ? "Timeline de atendimentos por profissional."
        : visualizacao === "semanal"
            ? "Visão geral dos atendimentos da semana."
            : "Calendário mensal de atendimentos."}
</p>
                </div>

                <div className="wb-agenda-controles">

                    <div className="wb-agenda-visualizacoes">
                        <button
                            type="button"
                            className={
                                visualizacao === "diaria"
                                    ? "ativo"
                                    : ""
                            }
                            onClick={() => setVisualizacao("diaria")}
                        >
                            Diária
                        </button>

                        <button
                            type="button"
                            className={
                                visualizacao === "semanal"
                                    ? "ativo"
                                    : ""
                            }
                            onClick={() => setVisualizacao("semanal")}
                        >
                            Semanal
                        </button>
                        <button
                            type="button"
                            className={
                                visualizacao === "mensal"
                                    ? "ativo"
                                    : ""
                            }
                            onClick={() => setVisualizacao("mensal")}
                        >
                            Mensal
                        </button>
                    </div>

                    <div className="wb-agenda-navegacao">
                        <button
                            type="button"
                            onClick={() => alterarPeriodo(-1)}
                            aria-label={
                                visualizacao === "mensal"
                                    ? "Mês anterior"
                                    : visualizacao === "semanal"
                                        ? "Semana anterior"
                                        : "Dia anterior"
                            }
                        >
                            ‹
                        </button>

                        <button
                            type="button"
                            onClick={irParaHoje}
                        >
                            Hoje
                        </button>

                        <button
                            type="button"
                            onClick={() => alterarPeriodo(1)}
                         aria-label={
                                visualizacao === "mensal"
                                    ? "Próximo mês"
                                    : visualizacao === "semanal"
                                        ? "Próxima semana"
                                        : "Próximo dia"
                            }
                        >
                            ›
                        </button>
                                
                    
                    </div>

                    <input
                        type="date"
                        value={dataSelecionada}
                        onChange={e =>
                            setDataSelecionada(e.target.value)
                        }
                        aria-label="Data da agenda"
                    />

                    <select
                        value={statusSelecionado}
                        onChange={e =>
                            setStatusSelecionado(e.target.value)
                        }
                        aria-label="Filtrar por status"
                    >
                        <option value="">
                            Todos os status
                        </option>

                        {Object.entries(STATUS).map(([valor, nome]) => (
                            <option key={valor} value={valor}>
                                {nome}
                            </option>
                        ))}
                    </select>

                </div>
            </section>

            <section className="wb-agenda-resumo">
               <span>
                    {visualizacao === "mensal"
                        ? `Mês: ${formatarData(periodoExibido.inicio)} a ${formatarData(periodoExibido.fim)}`
                        : visualizacao === "semanal"
                            ? `Período: ${formatarData(periodoExibido.inicio)} a ${formatarData(periodoExibido.fim)}`
                            : `Período: ${formatarData(dataSelecionada)}`}
                </span>

                <span>
                    {ehAdministrador
                        ? "Todos os profissionais"
                        : ehBarbeiro
                            ? "Minha agenda"
                            : "Agenda operacional"}
                </span>

                <span>
                    {agendamentos.length} agendamento(s)
                </span>
            </section>

            {erro && (
                <div className="wb-agenda-erro">
                    <span>{erro}</span>

                    <button
                        type="button"
                        onClick={carregarAgenda}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            {carregando ? (
    <div className="wb-agenda-feedback">
        Carregando agenda...
    </div>
) : erro ? null : visualizacao === "mensal" ? (
    renderizarAgendaMensal()
) : agendamentos.length === 0 ? (
    <div className="wb-agenda-vazio">
        <span className="material-symbols-rounded">
            event_available
        </span>

        <h3>Nenhum agendamento encontrado</h3>

        <p>
            Não existem agendamentos para o período selecionado.
        </p>
    </div>
) : (
    visualizacao === "semanal"
        ? renderizarAgendaSemanal()
        : renderizarAgendaDiaria()
)}

        </div>
    );
}

export default AgendaPage;
