
import { useCallback, useEffect, useState } from "react";

import { obterDashboardOperacional } from "../../../services/DashboardService";
import { useAdminPermissions } from "../../../hooks/useAdminPermissions";

import "./DashboardPage.css";

const STATUS_AGENDAMENTO = {
    1: "Pendente",
    2: "Confirmado",
    3: "Em atendimento",
    4: "Concluído",
    5: "Cancelado",
    6: "Não compareceu"
};

function formatarData(data) {
    if (!data) return "--";

    const [ano, mes, dia] = data.split("-");

    if (!ano || !mes || !dia) return "--";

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

function formatarPeriodo(inicio, fim) {
    return `${formatarHora(inicio)} - ${formatarHora(fim)}`;
}

function obterStatus(status) {
    return STATUS_AGENDAMENTO[status] || "Indefinido";
}

function DashboardPage() {
    const { hasRole } = useAdminPermissions();

    const ehAdministrador = hasRole("AdministradorBarber");
    const ehBarbeiro = hasRole("Barbeiro");

    const [dashboard, setDashboard] = useState(null);
    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState("");

    const carregarDashboard = useCallback(async () => {
        setCarregando(true);
        setErro("");

        try {
            const resultado = await obterDashboardOperacional();
            setDashboard(resultado);
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível carregar o dashboard."
            );
        } finally {
            setCarregando(false);
        }
    }, []);

    useEffect(() => {
        carregarDashboard();
    }, [carregarDashboard]);

    const resumo = dashboard?.agendamentos;

    const indicadores = [
        {
            titulo: "Total de agendamentos",
            valor: resumo?.total ?? 0,
            icone: "calendar_month"
        },
        {
            titulo: "Pendentes",
            valor: resumo?.pendentes ?? 0,
            icone: "schedule"
        },
        {
            titulo: "Confirmados",
            valor: resumo?.confirmados ?? 0,
            icone: "event_available"
        },
        {
            titulo: "Em atendimento",
            valor: resumo?.emAtendimento ?? 0,
            icone: "content_cut"
        },
        {
            titulo: "Concluídos",
            valor: resumo?.concluidos ?? 0,
            icone: "task_alt"
        },
        {
            titulo: "Cancelados",
            valor: resumo?.cancelados ?? 0,
            icone: "event_busy"
        },
        {
            titulo: "Não compareceu",
            valor: resumo?.naoCompareceu ?? 0,
            icone: "person_off"
        }
    ];

    if (carregando) {
        return (
            <div className="wb-dashboard">
                <div className="wb-dashboard-feedback">
                    Carregando dashboard...
                </div>
            </div>
        );
    }

    return (
        <div className="wb-dashboard">

            <header className="wb-dashboard-header">
                <div>
                    <h1>Dashboard</h1>

                    <p>
                        {ehAdministrador
                            ? "Visão geral da sua barbearia."
                            : ehBarbeiro
                                ? "Acompanhamento dos seus atendimentos."
                                : "Visão geral operacional."}
                    </p>

                    {dashboard?.dataReferencia && (
                        <span className="wb-dashboard-data">
                            {formatarData(dashboard.dataReferencia)}
                        </span>
                    )}
                </div>

                <button
                    type="button"
                    className="wb-dashboard-atualizar"
                    onClick={carregarDashboard}
                    disabled={carregando}
                >
                    <span className="material-symbols-rounded">
                        refresh
                    </span>
                    Atualizar
                </button>
            </header>

            {erro && (
                <div className="wb-dashboard-erro">
                    <p>{erro}</p>

                    <button
                        type="button"
                        onClick={carregarDashboard}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            {!erro && (
                <>
                    <section className="wb-dashboard-section">
                        <div className="wb-dashboard-section-header">
                            <div>
                                <h2>Resumo dos agendamentos</h2>
                                <p>
                                    Indicadores do dia atual.
                                </p>
                            </div>
                        </div>

                        <div className="wb-dashboard-indicadores">
                            {indicadores.map(item => (
                                <article
                                    className="wb-dashboard-card"
                                    key={item.titulo}
                                >
                                    <div className="wb-dashboard-card-topo">
                                        <span>{item.titulo}</span>

                                        <span className="material-symbols-rounded">
                                            {item.icone}
                                        </span>
                                    </div>

                                    <strong>{item.valor}</strong>
                                </article>
                            ))}
                        </div>
                    </section>

                    <section className="wb-dashboard-section">
                        <div className="wb-dashboard-section-header">
                            <div>
                                <h2>Próximos atendimentos</h2>
                                <p>
                                    Agendamentos pendentes e confirmados
                                    para hoje.
                                </p>
                            </div>
                        </div>

                        {!dashboard?.proximosAtendimentos?.length ? (
                            <div className="wb-dashboard-vazio">
                                Nenhum próximo atendimento encontrado.
                            </div>
                        ) : (
                            <div className="wb-dashboard-tabela-container">
                                <table className="wb-dashboard-tabela">
                                    <thead>
                                        <tr>
                                            <th>Horário</th>
                                            <th>Cliente</th>
                                            {ehAdministrador && (
                                                <th>Profissional</th>
                                            )}
                                            <th>Status</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        {dashboard.proximosAtendimentos.map(
                                            atendimento => (
                                                <tr key={atendimento.id}>
                                                    <td>
                                                        {formatarPeriodo(
                                                            atendimento.dataHoraInicio,
                                                            atendimento.dataHoraFim
                                                        )}
                                                    </td>

                                                    <td>
                                                        {atendimento.nomeCliente}
                                                    </td>

                                                    {ehAdministrador && (
                                                        <td>
                                                            {atendimento.nomeProfissional}
                                                        </td>
                                                    )}

                                                    <td>
                                                        <span className={
                                                            `wb-dashboard-status status-${atendimento.status}`
                                                        }>
                                                            {obterStatus(
                                                                atendimento.status
                                                            )}
                                                        </span>
                                                    </td>
                                                </tr>
                                            )
                                        )}
                                    </tbody>
                                </table>
                            </div>
                        )}
                    </section>
                </>
            )}
        </div>
    );
}

export default DashboardPage;
