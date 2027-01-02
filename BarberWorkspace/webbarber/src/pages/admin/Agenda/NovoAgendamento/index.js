import { useCallback, useEffect, useMemo, useState } from "react";
import { Link, useNavigate } from "react-router-dom";

import { useAdminPermissions } from "../../../../hooks/useAdminPermissions";
import ClienteService from "../../../../services/admin/ClienteService";
import ProfissionalService from "../../../../services/admin/ProfissionalService";
import AgendaService from "../../../../services/admin/AgendaService";

import "./NovoAgendamentoPage.css";

function obterDataLocal() {
    const hoje = new Date();
    const ano = hoje.getFullYear();
    const mes = String(hoje.getMonth() + 1).padStart(2, "0");
    const dia = String(hoje.getDate()).padStart(2, "0");

    return `${ano}-${mes}-${dia}`;
}

function formatarMoeda(valor) {
    return Number(valor || 0).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
}

function formatarHorario(data) {
    return new Intl.DateTimeFormat("pt-BR", {
        hour: "2-digit",
        minute: "2-digit",
        timeZone: "America/Sao_Paulo"
    }).format(new Date(data));
}

function NovoAgendamentoPage() {
    const navigate = useNavigate();

    const {
        hasRole,
        profissionalId: profissionalIdSessao
    } = useAdminPermissions();

    const ehAdministrador = hasRole("AdministradorBarber");
    const ehBarbeiro = hasRole("Barbeiro");

    const [clientes, setClientes] = useState([]);
    const [profissionais, setProfissionais] = useState([]);
    const [servicos, setServicos] = useState([]);
    const [horarios, setHorarios] = useState([]);

    const [clienteId, setClienteId] = useState("");
    const [profissionalId, setProfissionalId] = useState(
        ehBarbeiro ? profissionalIdSessao || "" : ""
    );
    const [servicoIds, setServicoIds] = useState([]);

    const [data, setData] = useState(obterDataLocal());
    const [horarioSelecionado, setHorarioSelecionado] = useState("");
    const [observacoes, setObservacoes] = useState("");
    const [pesquisaCliente, setPesquisaCliente] = useState("");

    const [carregandoInicial, setCarregandoInicial] = useState(true);
    const [carregandoServicos, setCarregandoServicos] = useState(false);
    const [carregandoHorarios, setCarregandoHorarios] = useState(false);
    const [salvando, setSalvando] = useState(false);

    const [erro, setErro] = useState("");
    const [sucesso, setSucesso] = useState("");

    // --------------------------------------------------
    // CARREGAMENTO INICIAL
    // --------------------------------------------------

    const carregarDadosIniciais = useCallback(async () => {
        setCarregandoInicial(true);
        setErro("");

        try {
            const [resultadoClientes, resultadoProfissionais] =
                await Promise.all([
                    ClienteService.listarClientes({
                        pageNumber: 1,
                        pageSize: 100
                    }),
                    ehAdministrador
                        ? ProfissionalService.listarProfissionais({
                            pageNumber: 1,
                            pageSize: 100,
                            status: 1
                        })
                        : Promise.resolve(null)
                ]);

            setClientes(resultadoClientes.itens || []);

            if (ehAdministrador) {
                setProfissionais(resultadoProfissionais?.itens || []);
            }
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível carregar os dados do agendamento."
            );
        } finally {
            setCarregandoInicial(false);
        }
    }, [ehAdministrador]);

    useEffect(() => {
        carregarDadosIniciais();
    }, [carregarDadosIniciais]);

    // --------------------------------------------------
    // CARREGAMENTO DOS SERVIÇOS DO PROFISSIONAL
    // --------------------------------------------------

    useEffect(() => {
        let ativo = true;

        async function carregarServicos() {
            setServicos([]);
            setServicoIds([]);
            setHorarios([]);
            setHorarioSelecionado("");

            if (!profissionalId) return;

            setCarregandoServicos(true);
            setErro("");

            try {
                const profissional =
                    await ProfissionalService.obterProfissionalPorId(
                        profissionalId
                    );

                if (!ativo) return;

                const servicosAtivos = (profissional.servicos || [])
                    .filter(servico =>
                        String(servico.status).toLowerCase() !== "false" &&
                        String(servico.status).toLowerCase() !== "inativo"
                    );

                setServicos(servicosAtivos);
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível carregar os serviços do profissional."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregandoServicos(false);
                }
            }
        }

        carregarServicos();

        return () => {
            ativo = false;
        };
    }, [profissionalId]);

    // --------------------------------------------------
    // SELEÇÃO DE SERVIÇOS
    // --------------------------------------------------

    function alternarServico(servicoId) {
        setServicoIds(atual =>
            atual.includes(servicoId)
                ? atual.filter(id => id !== servicoId)
                : [...atual, servicoId]
        );

        setHorarios([]);
        setHorarioSelecionado("");
    }

    const servicosSelecionados = useMemo(
        () => servicos.filter(servico =>
            servicoIds.includes(servico.servicoId)
        ),
        [servicos, servicoIds]
    );

    const valorEstimado = useMemo(
        () => servicosSelecionados.reduce(
            (total, servico) =>
                total + Number(
                    servico.valorPersonalizado ??
                    servico.valorPadrao ??
                    0
                ),
            0
        ),
        [servicosSelecionados]
    );

    // --------------------------------------------------
    // CONSULTA DE DISPONIBILIDADE
    // --------------------------------------------------

    useEffect(() => {
        let ativo = true;

        async function carregarDisponibilidade() {
            setHorarios([]);
            setHorarioSelecionado("");

            if (
                !profissionalId ||
                servicoIds.length === 0 ||
                !data
            ) {
                return;
            }

            setCarregandoHorarios(true);
            setErro("");

            try {
                const resultado =
                    await AgendaService.obterDisponibilidade({
                        profissionalId,
                        servicoIds,
                        data
                    });

                if (ativo) {
                    setHorarios(resultado.horarios || []);
                }
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível consultar os horários disponíveis."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregandoHorarios(false);
                }
            }
        }

        carregarDisponibilidade();

        return () => {
            ativo = false;
        };
    }, [profissionalId, servicoIds, data]);

    // --------------------------------------------------
    // PESQUISA DE CLIENTES
    // --------------------------------------------------

    async function pesquisarClientes() {
        setErro("");

        try {
            const resultado = await ClienteService.listarClientes({
                pageNumber: 1,
                pageSize: 100,
                searchTerm: pesquisaCliente.trim() || null
            });

            setClientes(resultado.itens || []);
            setClienteId("");
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível pesquisar os clientes."
            );
        }
    }

    // --------------------------------------------------
    // CRIAÇÃO DO AGENDAMENTO
    // --------------------------------------------------

    async function salvarAgendamento(event) {
        event.preventDefault();

        setErro("");
        setSucesso("");

        if (!clienteId) {
            setErro("Selecione o cliente.");
            return;
        }

        if (!profissionalId) {
            setErro("Selecione o profissional.");
            return;
        }

        if (servicoIds.length === 0) {
            setErro("Selecione ao menos um serviço.");
            return;
        }

        if (!horarioSelecionado) {
            setErro("Selecione um horário disponível.");
            return;
        }

        setSalvando(true);

        try {
            const resultado = await AgendaService.criarAgendamento({
                clienteId,
                profissionalId,
                servicoIds,
                dataHoraInicio: horarioSelecionado,
                observacoes: observacoes.trim() || null
            });

            setSucesso("Agendamento criado com sucesso.");

            navigate(`/admin/agenda/${resultado.id}`, {
                state: {
                    mensagem: "Agendamento criado com sucesso."
                }
            });
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível criar o agendamento."
            );
        } finally {
            setSalvando(false);
        }
    }

    if (carregandoInicial) {
        return (
            <div className="wb-novo-agendamento-feedback">
                Carregando dados do agendamento...
            </div>
        );
    }

    return (
        <div className="wb-novo-agendamento">

            <header className="wb-novo-agendamento-header">
                <Link
                    to="/admin/agenda"
                    className="wb-novo-agendamento-voltar"
                >
                    <span className="material-symbols-rounded">
                        arrow_back
                    </span>
                    Voltar para agenda
                </Link>

                <div>
                    <h1>Novo agendamento</h1>
                    <p>
                        Preencha os dados para reservar um horário na agenda.
                    </p>
                </div>
            </header>

            {erro && (
                <div className="wb-novo-agendamento-alerta erro">
                    {erro}
                </div>
            )}

            {sucesso && (
                <div className="wb-novo-agendamento-alerta sucesso">
                    {sucesso}
                </div>
            )}

            <form onSubmit={salvarAgendamento}>

                {/* CLIENTE */}

                <section className="wb-novo-agendamento-card">
                    <div className="wb-novo-agendamento-titulo">
                        <span className="material-symbols-rounded">
                            person
                        </span>
                        <h2>Cliente</h2>
                    </div>

                    <div className="wb-novo-agendamento-pesquisa">
                        <input
                            type="search"
                            value={pesquisaCliente}
                            onChange={event =>
                                setPesquisaCliente(event.target.value)
                            }
                            placeholder="Pesquisar por nome ou CPF"
                        />

                        <button
                            type="button"
                            onClick={pesquisarClientes}
                        >
                            Pesquisar
                        </button>
                    </div>

                    <label htmlFor="clienteId">
                        Cliente
                    </label>

                    <select
                        id="clienteId"
                        value={clienteId}
                        onChange={event =>
                            setClienteId(event.target.value)
                        }
                        required
                    >
                        <option value="">
                            Selecione o cliente
                        </option>

                        {clientes.map(cliente => (
                            <option
                                key={cliente.id}
                                value={cliente.id}
                            >
                                {`${cliente.nome} ${cliente.sobrenome || ""}`}
                                {cliente.cpf ? ` - ${cliente.cpf}` : ""}
                            </option>
                        ))}
                    </select>

                    {clientes.length === 0 && (
                        <small>
                            Nenhum cliente encontrado.
                        </small>
                    )}
                </section>

                {/* PROFISSIONAL */}

                <section className="wb-novo-agendamento-card">
                    <div className="wb-novo-agendamento-titulo">
                        <span className="material-symbols-rounded">
                            content_cut
                        </span>
                        <h2>Profissional</h2>
                    </div>

                    {ehAdministrador ? (
                        <>
                            <label htmlFor="profissionalId">
                                Profissional
                            </label>

                            <select
                                id="profissionalId"
                                value={profissionalId}
                                onChange={event =>
                                    setProfissionalId(event.target.value)
                                }
                                required
                            >
                                <option value="">
                                    Selecione o profissional
                                </option>

                                {profissionais.map(profissional => (
                                    <option
                                        key={profissional.id}
                                        value={profissional.id}
                                    >
                                        {`${profissional.nome} ${profissional.sobrenome || ""}`}
                                    </option>
                                ))}
                            </select>
                        </>
                    ) : (
                        <div className="wb-novo-agendamento-profissional-fixo">
                            Profissional vinculado à sua sessão.
                        </div>
                    )}
                </section>

                {/* SERVIÇOS */}

                <section className="wb-novo-agendamento-card">
                    <div className="wb-novo-agendamento-titulo">
                        <span className="material-symbols-rounded">
                            design_services
                        </span>
                        <h2>Serviços</h2>
                    </div>

                    {!profissionalId ? (
                        <p className="wb-novo-agendamento-ajuda">
                            Selecione um profissional para consultar os serviços.
                        </p>
                    ) : carregandoServicos ? (
                        <p>Carregando serviços...</p>
                    ) : servicos.length === 0 ? (
                        <p className="wb-novo-agendamento-ajuda">
                            Nenhum serviço ativo vinculado ao profissional.
                        </p>
                    ) : (
                        <div className="wb-novo-agendamento-servicos">
                            {servicos.map(servico => {
                                const selecionado =
                                    servicoIds.includes(servico.servicoId);

                                const valor =
                                    servico.valorPersonalizado ??
                                    servico.valorPadrao;

                                const duracao =
                                    servico.duracaoPersonalizadaMinutos ??
                                    servico.duracaoPadraoMinutos;

                                return (
                                    <label
                                        key={servico.servicoId}
                                        className={[
                                            "wb-novo-agendamento-servico",
                                            selecionado ? "selecionado" : ""
                                        ].join(" ")}
                                    >
                                        <input
                                            type="checkbox"
                                            checked={selecionado}
                                            onChange={() =>
                                                alternarServico(servico.servicoId)
                                            }
                                        />

                                        <span className="wb-novo-agendamento-servico-info">
                                            <strong>
                                                {servico.nomeServico}
                                            </strong>

                                            <small>
                                                {duracao} minutos
                                            </small>
                                        </span>

                                        <strong>
                                            {formatarMoeda(valor)}
                                        </strong>
                                    </label>
                                );
                            })}
                        </div>
                    )}

                    {servicosSelecionados.length > 0 && (
                        <div className="wb-novo-agendamento-total">
                            <span>
                                {servicosSelecionados.length} serviço(s)
                            </span>

                            <strong>
                                {formatarMoeda(valorEstimado)}
                            </strong>
                        </div>
                    )}
                </section>

                {/* DATA E HORÁRIO */}

                <section className="wb-novo-agendamento-card">
                    <div className="wb-novo-agendamento-titulo">
                        <span className="material-symbols-rounded">
                            calendar_month
                        </span>
                        <h2>Data e horário</h2>
                    </div>

                    <label htmlFor="dataAgendamento">
                        Data
                    </label>

                    <input
                        id="dataAgendamento"
                        type="date"
                        value={data}
                        min={obterDataLocal()}
                        onChange={event => setData(event.target.value)}
                        required
                    />

                    <div className="wb-novo-agendamento-horarios">
                        <label>
                            Horários disponíveis
                        </label>

                        {!profissionalId || servicoIds.length === 0 ? (
                            <p className="wb-novo-agendamento-ajuda">
                                Selecione profissional e serviços para consultar
                                os horários.
                            </p>
                        ) : carregandoHorarios ? (
                            <p>Consultando disponibilidade...</p>
                        ) : horarios.length === 0 ? (
                            <p className="wb-novo-agendamento-ajuda">
                                Não há horários disponíveis para os critérios selecionados.
                            </p>
                        ) : (
                            <div className="wb-novo-agendamento-grade-horarios">
                                {horarios.map(horario => (
                                    <button
                                        type="button"
                                        key={horario.dataHoraInicio}
                                        className={
                                            horarioSelecionado === horario.dataHoraInicio
                                                ? "selecionado"
                                                : ""
                                        }
                                        onClick={() =>
                                            setHorarioSelecionado(
                                                horario.dataHoraInicio
                                            )
                                        }
                                    >
                                        {formatarHorario(horario.dataHoraInicio)}
                                    </button>
                                ))}
                            </div>
                        )}
                    </div>
                </section>

                {/* OBSERVAÇÕES */}

                <section className="wb-novo-agendamento-card">
                    <div className="wb-novo-agendamento-titulo">
                        <span className="material-symbols-rounded">
                            notes
                        </span>
                        <h2>Observações</h2>
                    </div>

                    <textarea
                        value={observacoes}
                        onChange={event =>
                            setObservacoes(event.target.value)
                        }
                        rows={4}
                        maxLength={1000}
                        placeholder="Informações adicionais sobre o atendimento..."
                    />
                </section>

                {/* AÇÕES */}

                <footer className="wb-novo-agendamento-acoes">
                    <Link to="/admin/agenda">
                        Cancelar
                    </Link>

                    <button
                        type="submit"
                        disabled={salvando || carregandoHorarios}
                    >
                        {salvando
                            ? "Salvando..."
                            : "Criar agendamento"}
                    </button>
                </footer>

            </form>
        </div>
    );
}

export default NovoAgendamentoPage;