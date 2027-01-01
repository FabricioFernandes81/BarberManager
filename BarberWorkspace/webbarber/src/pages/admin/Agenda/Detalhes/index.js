
import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";

import AgendaService from "../../../../services/admin/AgendaService";

import "./DetalhesAgendamentoPage.css";

const STATUS = {
    1: "Pendente",
    2: "Confirmado",
    3: "Em atendimento",
    4: "Concluído",
    5: "Cancelado",
    6: "Não compareceu"
};

function formatarDataHora(data) {
    if (!data) return "--";

    return new Intl.DateTimeFormat("pt-BR", {
        dateStyle: "short",
        timeStyle: "short",
        timeZone: "America/Sao_Paulo"
    }).format(new Date(data));
}

function formatarMoeda(valor) {
    return Number(valor || 0).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
}

function obterStatus(status) {
    return STATUS[status] || "Indefinido";
}

function DetalhesAgendamentoPage() {
    const { id } = useParams();

    const [agendamento, setAgendamento] = useState(null);
    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState("");

    useEffect(() => {
        let ativo = true;

        async function carregarDetalhes() {
            setCarregando(true);
            setErro("");
            setAgendamento(null);

            try {
                const resultado =
                    await AgendaService.obterDetalhesAgendamento(id);

                if (ativo) {
                    setAgendamento(resultado);
                }
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível carregar os detalhes do agendamento."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregando(false);
                }
            }
        }

        carregarDetalhes();

        return () => {
            ativo = false;
        };
    }, [id]);

    if (carregando) {
        return (
            <div className="wb-agendamento-feedback">
                Carregando detalhes do agendamento...
            </div>
        );
    }

    return (
        <div className="wb-agendamento-detalhes">

            <header className="wb-agendamento-detalhes-header">
                <Link
                    to="/admin/agenda"
                    className="wb-agendamento-voltar"
                >
                    <span className="material-symbols-rounded">
                        arrow_back
                    </span>

                    Voltar para agenda
                </Link>

                <div>
                    <h1>Detalhes do agendamento</h1>

                    <p>
                        Informações completas do atendimento.
                    </p>
                </div>
            </header>

            {erro ? (
                <section className="wb-agendamento-detalhes-erro">
                    <span className="material-symbols-rounded">
                        error
                    </span>

                    <h2>Não foi possível carregar o agendamento</h2>

                    <p>{erro}</p>

                    <Link to="/admin/agenda">
                        Voltar para agenda
                    </Link>
                </section>
            ) : agendamento ? (
                <>
                    <section className="wb-agendamento-detalhes-status">
                        <div>
                            <span className="wb-agendamento-label">
                                Status do atendimento
                            </span>

                            <span className={`agenda-status status-${agendamento.status}`}>
                                {obterStatus(agendamento.status)}
                            </span>
                        </div>

                        <div>
                            <span className="wb-agendamento-label">
                                Identificador
                            </span>

                            <small>{agendamento.id}</small>
                        </div>
                    </section>

                    <section className="wb-agendamento-detalhes-grid">

                        <article className="wb-agendamento-detalhes-card">
                            <div className="wb-agendamento-card-titulo">
                                <span className="material-symbols-rounded">
                                    person
                                </span>

                                <h2>Cliente</h2>
                            </div>

                            <p className="wb-agendamento-destaque">
                                {agendamento.nomeCliente}
                            </p>
                        </article>

                        <article className="wb-agendamento-detalhes-card">
                            <div className="wb-agendamento-card-titulo">
                                <span className="material-symbols-rounded">
                                    content_cut
                                </span>

                                <h2>Profissional</h2>
                            </div>

                            <p className="wb-agendamento-destaque">
                                {agendamento.nomeProfissional}
                            </p>
                        </article>

                        <article className="wb-agendamento-detalhes-card">
                            <div className="wb-agendamento-card-titulo">
                                <span className="material-symbols-rounded">
                                    calendar_month
                                </span>

                                <h2>Data e horário</h2>
                            </div>

                            <div className="wb-agendamento-info-linha">
                                <span>Início</span>
                                <strong>
                                    {formatarDataHora(agendamento.dataHoraInicio)}
                                </strong>
                            </div>

                            <div className="wb-agendamento-info-linha">
                                <span>Término</span>
                                <strong>
                                    {formatarDataHora(agendamento.dataHoraFim)}
                                </strong>
                            </div>
                        </article>

                    </section>

                    <section className="wb-agendamento-detalhes-card wb-agendamento-servicos">
                        <div className="wb-agendamento-card-titulo">
                            <span className="material-symbols-rounded">
                                content_cut
                            </span>

                            <h2>Serviços contratados</h2>
                        </div>

                        {agendamento.servicos?.length > 0 ? (
                            <div className="wb-agendamento-servicos-lista">
                                {agendamento.servicos.map((servico, index) => (
                                    <div
                                        className="wb-agendamento-servico-item"
                                        key={`${servico.servicoId}-${index}`}
                                    >
                                        <div>
                                            <strong>
                                                {servico.nomeServico}
                                            </strong>

                                            <small>
                                                {servico.duracaoMinutos} minutos
                                            </small>
                                        </div>

                                        <strong>
                                            {formatarMoeda(servico.valor)}
                                        </strong>
                                    </div>
                                ))}
                            </div>
                        ) : (
                            <p className="wb-agendamento-sem-dados">
                                Nenhum serviço informado.
                            </p>
                        )}

                        <div className="wb-agendamento-total">
                            <span>Valor total</span>

                            <strong>
                                {formatarMoeda(agendamento.valorTotal)}
                            </strong>
                        </div>
                    </section>

                    {agendamento.observacoes && (
                        <section className="wb-agendamento-detalhes-card">
                            <div className="wb-agendamento-card-titulo">
                                <span className="material-symbols-rounded">
                                    notes
                                </span>

                                <h2>Observações</h2>
                            </div>

                            <p className="wb-agendamento-texto">
                                {agendamento.observacoes}
                            </p>
                        </section>
                    )}

                    {agendamento.status === 5 && (
                        <section className="wb-agendamento-detalhes-card wb-agendamento-cancelamento">
                            <div className="wb-agendamento-card-titulo">
                                <span className="material-symbols-rounded">
                                    event_busy
                                </span>

                                <h2>Informações do cancelamento</h2>
                            </div>

                            <div className="wb-agendamento-info-linha">
                                <span>Data do cancelamento</span>

                                <strong>
                                    {formatarDataHora(agendamento.dataCancelamento)}
                                </strong>
                            </div>

                            <div className="wb-agendamento-info-linha">
                                <span>Motivo</span>

                                <strong>
                                    {agendamento.motivoCancelamento || "Não informado"}
                                </strong>
                            </div>
                        </section>
                    )}
                </>
            ) : null}
        </div>
    );
}

export default DetalhesAgendamentoPage;
