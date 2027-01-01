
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
    const [executandoAcao, setExecutandoAcao] = useState(false);
    const [mensagem, setMensagem] = useState("");
    const [erroAcao, setErroAcao] = useState("");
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


    async function executarAcao(acao) {
    if (!agendamento || executandoAcao) return;

    setExecutandoAcao(true);
    setMensagem("");
    setErroAcao("");

    try {
        let resultado;

        switch (acao) {
            case "confirmar":
                resultado = await AgendaService.confirmarAgendamento(
                    agendamento.id
                );
                setMensagem("Agendamento confirmado com sucesso.");
                break;

            case "iniciar":
                resultado = await AgendaService.iniciarAtendimento(
                    agendamento.id
                );
                setMensagem("Atendimento iniciado com sucesso.");
                break;

            case "concluir":
                resultado = await AgendaService.concluirAtendimento(
                    agendamento.id
                );
                setMensagem("Atendimento concluído com sucesso.");
                break;

            case "cancelar": {
                const motivo = window.prompt(
                    "Informe o motivo do cancelamento:"
                );

                if (motivo === null) return;

                resultado = await AgendaService.cancelarAgendamento(
                    agendamento.id,
                    motivo.trim() || null
                );

                setMensagem("Agendamento cancelado com sucesso.");
                break;
            }

            default:
                return;
        }

        const atualizado =
            await AgendaService.obterDetalhesAgendamento(id);

        setAgendamento(atualizado);

    } catch (error) {
        setErroAcao(
            error.message || "Não foi possível executar a operação."
        );
    } finally {
        setExecutandoAcao(false);
    }
}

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
                    <section className="wb-agendamento-acoes">

    <div className="wb-agendamento-card-titulo">
        <span className="material-symbols-rounded">
            settings
        </span>

        <h2>Ações do agendamento</h2>
    </div>

    {mensagem && (
        <p className="wb-agendamento-mensagem-sucesso">
            {mensagem}
        </p>
    )}

    {erroAcao && (
        <p className="wb-agendamento-mensagem-erro">
            {erroAcao}
        </p>
    )}

    <div className="wb-agendamento-acoes-botoes">

        {agendamento.status === 1 && (
            <>
                <button
                    type="button"
                    disabled={executandoAcao}
                    onClick={() => executarAcao("confirmar")}
                >
                    Confirmar agendamento
                </button>

                <button
                    type="button"
                    className="wb-btn-cancelar"
                    disabled={executandoAcao}
                    onClick={() => executarAcao("cancelar")}
                >
                    Cancelar agendamento
                </button>
            </>
        )}

        {agendamento.status === 2 && (
            <>
                <button
                    type="button"
                    disabled={executandoAcao}
                    onClick={() => executarAcao("iniciar")}
                >
                    Iniciar atendimento
                </button>

                <button
                    type="button"
                    className="wb-btn-cancelar"
                    disabled={executandoAcao}
                    onClick={() => executarAcao("cancelar")}
                >
                    Cancelar agendamento
                </button>
            </>
        )}

        {agendamento.status === 3 && (
            <button
                type="button"
                disabled={executandoAcao}
                onClick={() => executarAcao("concluir")}
            >
                Concluir atendimento
            </button>
        )}

        {agendamento.status >= 4 && (
            <p className="wb-agendamento-sem-acoes">
                Não existem ações disponíveis para este status.
            </p>
        )}

    </div>

    {executandoAcao && (
        <small>Processando operação...</small>
    )}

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
