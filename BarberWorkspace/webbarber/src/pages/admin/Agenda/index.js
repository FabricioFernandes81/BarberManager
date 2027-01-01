
import { useCallback, useEffect, useState } from "react";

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

function formatarHora(data) {
    if (!data) return "--";

    return new Intl.DateTimeFormat("pt-BR", {
        hour: "2-digit",
        minute: "2-digit",
        timeZone: "America/Sao_Paulo"
    }).format(new Date(data));
}

function obterStatus(status) {
    return STATUS[status] || "Indefinido";
}

function obterClasseStatus(status) {
    return `agenda-status status-${status}`;
}

function agruparPorProfissional(agendamentos) {
    const grupos = {};

    agendamentos.forEach(item => {
        const nome = item.nomeProfissional || "Profissional";

        if (!grupos[nome]) {
            grupos[nome] = [];
        }

        grupos[nome].push(item);
    });

    return Object.entries(grupos)
        .map(([nome, itens]) => ({
            nome,
            itens: itens.sort(
                (a, b) =>
                    new Date(a.dataHoraInicio) -
                    new Date(b.dataHoraInicio)
            )
        }))
        .sort((a, b) => a.nome.localeCompare(b.nome));
}

function AgendaPage() {
    const { hasRole } = useAdminPermissions();

    const ehAdministrador = hasRole("AdministradorBarber");
    const ehBarbeiro = hasRole("Barbeiro");

    const [dataSelecionada, setDataSelecionada] = useState(
        obterDataLocal()
    );

    const [statusSelecionado, setStatusSelecionado] = useState("");

    const [agendamentos, setAgendamentos] = useState([]);
    const [carregando, setCarregando] = useState(false);
    const [erro, setErro] = useState("");

    const carregarAgenda = useCallback(async () => {
        setCarregando(true);
        setErro("");

        try {
            let pagina = 1;
            let totalPaginas = 1;
            let todosAgendamentos = [];

            while (pagina <= totalPaginas) {
                const resultado =
                    await AgendaService.obterAgendaPeriodo({
                        inicio: dataSelecionada,
                        fim: dataSelecionada,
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
    }, [dataSelecionada, statusSelecionado]);

    useEffect(() => {
        carregarAgenda();
    }, [carregarAgenda]);

    const profissionais = agruparPorProfissional(agendamentos);

    function irParaHoje() {
        setDataSelecionada(obterDataLocal());
    }

    function alterarDia(diferenca) {
        const data = new Date(
            `${dataSelecionada}T12:00:00`
        );

        data.setDate(data.getDate() + diferenca);

        setDataSelecionada(obterDataLocal(data));
    }

    return (
        <div className="wb-agenda">

            <header className="wb-agenda-header">
                <div>
                    <h1>Minha agenda</h1>
                    <p>
                        Acompanhe os horários e status dos atendimentos.
                    </p>
                </div>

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
                    <h2>Agenda diária</h2>
                    <p>Visualização dos agendamentos por profissional.</p>
                </div>

                <div className="wb-agenda-controles">

                    <div className="wb-agenda-navegacao">
                        <button
                            type="button"
                            onClick={() => alterarDia(-1)}
                            aria-label="Dia anterior"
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
                            onClick={() => alterarDia(1)}
                            aria-label="Próximo dia"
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
                        <option value="">Todos os status</option>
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
                    Período: {formatarData(dataSelecionada)}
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
            ) : !erro && agendamentos.length === 0 ? (
                <div className="wb-agenda-vazio">
                    <span className="material-symbols-rounded">
                        event_available
                    </span>

                    <h3>Nenhum agendamento encontrado</h3>
                    <p>
                        Não existem agendamentos para a data selecionada.
                    </p>
                </div>
            ) : !erro && (
                <section className="wb-agenda-grade">
                    {profissionais.map(profissional => (
                        <div
                            className="wb-agenda-coluna"
                            key={profissional.nome}
                        >
                            <header className="wb-agenda-coluna-header">
                                <span>{profissional.nome}</span>

                                <small>
                                    {profissional.itens.length} agendamento(s)
                                </small>
                            </header>

                            <div className="wb-agenda-coluna-itens">
                                {profissional.itens.map(item => (
                                    <article
                                        className="wb-agenda-card"
                                        key={item.id}
                                    >
                                        <div className="wb-agenda-card-topo">
                                            <strong>
                                                {formatarHora(item.dataHoraInicio)}
                                                {" - "}
                                                {formatarHora(item.dataHoraFim)}
                                            </strong>

                                            <span className={obterClasseStatus(item.status)}>
                                                {obterStatus(item.status)}
                                            </span>
                                        </div>

                                        <h3>{item.nomeCliente}</h3>

                                        <div className="wb-agenda-card-info">
                                            <span>
                                                <span className="material-symbols-rounded">
                                                    person
                                                </span>
                                                {item.nomeProfissional}
                                            </span>

                                            <span>
                                                <span className="material-symbols-rounded">
                                                    payments
                                                </span>
                                                {Number(item.valorTotal || 0)
                                                    .toLocaleString("pt-BR", {
                                                        style: "currency",
                                                        currency: "BRL"
                                                    })}
                                            </span>
                                        </div>

                                        {item.observacoes && (
                                            <p className="wb-agenda-observacoes">
                                                {item.observacoes}
                                            </p>
                                        )}
                                    </article>
                                ))}
                            </div>
                        </div>
                    ))}
                </section>
            )}
        </div>
    );
}

export default AgendaPage;
