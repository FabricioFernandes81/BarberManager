
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import BarbeariaPublicaService from "../../../services/public/BarbeariaPublicaService";

import "./styles.css";

function formatarValor(valor) {
    return new Intl.NumberFormat("pt-BR", {
        style: "currency",
        currency: "BRL"
    }).format(valor || 0);
}

function formatarDuracao(minutos) {
    if (!minutos || minutos <= 0) {
        return "Duração não informada";
    }

    const horas = Math.floor(minutos / 60);
    const restante = minutos % 60;

    if (horas === 0) {
        return `${restante} min`;
    }

    if (restante === 0) {
        return `${horas}h`;
    }

    return `${horas}h ${restante}min`;
}

function BarbeariaPage() {
    const { slug } = useParams();
const navigate = useNavigate();
    // Dados da barbearia
    const [barbearia, setBarbearia] = useState(null);
    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState("");

    // Catálogo de serviços
    const [servicos, setServicos] = useState([]);
    const [carregandoServicos, setCarregandoServicos] = useState(true);
    const [erroServicos, setErroServicos] = useState("");

    // Seleção do serviço
    const [servicoSelecionado, setServicoSelecionado] = useState(null);

    // Catálogo de profissionais
    const [profissionais, setProfissionais] = useState([]);
    const [carregandoProfissionais, setCarregandoProfissionais] =
        useState(false);
    const [erroProfissionais, setErroProfissionais] = useState("");

    // Seleção do profissional
    const [profissionalSelecionado, setProfissionalSelecionado] =
        useState(null);

    // Carrega os dados públicos da barbearia
    useEffect(() => {
        let ativo = true;

        async function carregarBarbearia() {
            try {
                setCarregando(true);
                setErro("");
                setBarbearia(null);

                const resultado =
                    await BarbeariaPublicaService.obterPorSlug(slug);

                if (ativo) {
                    setBarbearia(resultado);
                }
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível carregar os dados da barbearia."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregando(false);
                }
            }
        }

        carregarBarbearia();

        return () => {
            ativo = false;
        };
    }, [slug]);

    // Carrega os serviços disponíveis para agendamento online
    useEffect(() => {
        let ativo = true;

        async function carregarServicos() {
            try {
                setCarregandoServicos(true);
                setErroServicos("");
                setServicos([]);

                const resultado =
                    await BarbeariaPublicaService.listarServicos(slug);

                if (ativo) {
                    setServicos(
                        Array.isArray(resultado) ? resultado : []
                    );
                }
            } catch (error) {
                if (ativo) {
                    setErroServicos(
                        error.message ||
                        "Não foi possível carregar os serviços."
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
    }, [slug]);

    // Carrega profissionais conforme o serviço selecionado
    useEffect(() => {
        let ativo = true;

        async function carregarProfissionais() {
            if (!servicoSelecionado?.id) {
                setProfissionais([]);
                setErroProfissionais("");
                setCarregandoProfissionais(false);
                return;
            }

            try {
                setCarregandoProfissionais(true);
                setErroProfissionais("");
                setProfissionais([]);

                const resultado =
                    await BarbeariaPublicaService.listarProfissionais(
                        slug,
                        servicoSelecionado.id
                    );

                if (ativo) {
                    setProfissionais(
                        Array.isArray(resultado) ? resultado : []
                    );
                }
            } catch (error) {
                if (ativo) {
                    setErroProfissionais(
                        error.message ||
                        "Não foi possível carregar os profissionais."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregandoProfissionais(false);
                }
            }
        }

        carregarProfissionais();

        return () => {
            ativo = false;
        };
    }, [slug, servicoSelecionado?.id]);

    // Seleciona o serviço e limpa a seleção anterior
    function selecionarServico(servico) {
        setServicoSelecionado(servico);
        setProfissionalSelecionado(null);
        setProfissionais([]);
        setErroProfissionais("");
    }

    // Seleciona o profissional
    function selecionarProfissional(profissional) {
        setProfissionalSelecionado(profissional);
    }

    function continuarAgendamento() {
    if (!servicoSelecionado || !profissionalSelecionado) {
        return;
    }

    navigate(`/b/${encodeURIComponent(slug)}/agendar`, {
        state: {
            servico: servicoSelecionado,
            profissional: profissionalSelecionado
        }
    });
}

    // Estado de carregamento da barbearia
    if (carregando) {
        return (
            <section className="barbearia-publica">
                <div className="barbearia-estado">
                    <div className="barbearia-spinner" />
                    <p>Carregando barbearia...</p>
                </div>
            </section>
        );
    }

    // Erro ao localizar a barbearia
    if (erro || !barbearia) {
        return (
            <section className="barbearia-publica">
                <div className="barbearia-estado">
                    <h1>Barbearia não encontrada</h1>
                    <p>
                        {erro ||
                            "Não foi possível localizar esta barbearia."}
                    </p>
                </div>
            </section>
        );
    }

    return (
        <section className="barbearia-publica">

            {/* Dados da barbearia */}
            <div className="barbearia-card">
                <div className="barbearia-logo-container">
                    {barbearia.logoUrl ? (
                        <img
                            src={barbearia.logoUrl}
                            alt={`Logotipo de ${barbearia.nomeFantasia}`}
                            className="barbearia-logo"
                        />
                    ) : (
                        <div className="barbearia-logo-placeholder">
                            {barbearia.nomeFantasia?.charAt(0) || "B"}
                        </div>
                    )}
                </div>

                <div className="barbearia-informacoes">
                    <h1>{barbearia.nomeFantasia}</h1>

                    {barbearia.telefone && (
                        <p>
                            <strong>Telefone:</strong>{" "}
                            {barbearia.telefone}
                        </p>
                    )}

                    <span className="barbearia-status">
                        Agendamentos online
                    </span>
                </div>
            </div>

            {/* Catálogo de serviços */}
            <div className="servicos-publicos">
                <div className="servicos-publicos-header">
                    <h2>Nossos serviços</h2>
                    <p>
                        Confira os serviços disponíveis para agendamento.
                    </p>
                </div>

                {carregandoServicos && (
                    <div className="servicos-estado">
                        <div className="barbearia-spinner" />
                        <p>Carregando serviços...</p>
                    </div>
                )}

                {!carregandoServicos && erroServicos && (
                    <div className="servicos-estado servicos-erro">
                        <p>{erroServicos}</p>
                    </div>
                )}

                {!carregandoServicos &&
                    !erroServicos &&
                    servicos.length === 0 && (
                        <div className="servicos-estado">
                            <p>
                                Nenhum serviço disponível para agendamento
                                online no momento.
                            </p>
                        </div>
                    )}

                {!carregandoServicos &&
                    !erroServicos &&
                    servicos.length > 0 && (
                        <div className="servicos-grid">
                            {servicos.map((servico) => {
                                const selecionado =
                                    servicoSelecionado?.id === servico.id;

                                return (
                                    <article
                                        key={servico.id}
                                        className={`servico-card ${
                                            selecionado
                                                ? "servico-card-selecionado"
                                                : ""
                                        }`}
                                        style={{
                                            borderLeftColor:
                                                servico.categoria?.cor ||
                                                "var(--bm-accent, #b58b55)"
                                        }}
                                    >
                                        <div className="servico-card-header">
                                            <span className="servico-categoria">
                                                {servico.categoria?.icone || "✂"}
                                                {" "}
                                                {servico.categoria?.nome ||
                                                    "Serviço"}
                                            </span>
                                        </div>

                                        <h3>{servico.nome}</h3>

                                        {servico.descricao && (
                                            <p className="servico-descricao">
                                                {servico.descricao}
                                            </p>
                                        )}

                                        <div className="servico-card-footer">
                                            <strong className="servico-valor">
                                                {formatarValor(servico.valor)}
                                            </strong>

                                            <span className="servico-duracao">
                                                {formatarDuracao(
                                                    servico.duracaoMinutos
                                                )}
                                            </span>
                                        </div>

                                        <button
                                            type="button"
                                            className="servico-selecionar-btn"
                                            onClick={() =>
                                                selecionarServico(servico)
                                            }
                                            aria-pressed={selecionado}
                                        >
                                            {selecionado
                                                ? "Serviço selecionado"
                                                : "Selecionar serviço"}
                                        </button>
                                    </article>
                                );
                            })}
                        </div>
                    )}
            </div>

            {/* Profissionais vinculados ao serviço selecionado */}
            {servicoSelecionado && (
                <div className="profissionais-publicos">
                    <div className="profissionais-publicos-header">
                        <h2>Escolha um profissional</h2>

                        <p>
                            Profissionais disponíveis para:{" "}
                            <strong>{servicoSelecionado.nome}</strong>
                        </p>
                    </div>

                    {carregandoProfissionais && (
                        <div className="profissionais-estado">
                            <div className="barbearia-spinner" />
                            <p>Carregando profissionais...</p>
                        </div>
                    )}

                    {!carregandoProfissionais && erroProfissionais && (
                        <div className="profissionais-estado profissionais-erro">
                            <p>{erroProfissionais}</p>
                        </div>
                    )}

                    {!carregandoProfissionais &&
                        !erroProfissionais &&
                        profissionais.length === 0 && (
                            <div className="profissionais-estado">
                                <p>
                                    Nenhum profissional disponível para este
                                    serviço.
                                </p>
                            </div>
                        )}

                    {!carregandoProfissionais &&
                        !erroProfissionais &&
                        profissionais.length > 0 && (
                            <div className="profissionais-grid">
                                {profissionais.map((profissional) => {
                                    const selecionado =
                                        profissionalSelecionado?.id ===
                                        profissional.id;

                                    return (
                                        <article
                                            key={profissional.id}
                                            className={`profissional-card ${
                                                selecionado
                                                    ? "profissional-card-selecionado"
                                                    : ""
                                            }`}
                                        >
                                            <div className="profissional-foto-container">
                                                {profissional.foto ? (
                                                    <img
                                                        src={profissional.foto}
                                                        alt={profissional.nome}
                                                        className="profissional-foto"
                                                    />
                                                ) : (
                                                    <div className="profissional-foto-placeholder">
                                                        {profissional.nome?.charAt(0) ||
                                                            "P"}
                                                    </div>
                                                )}
                                            </div>

                                            <div className="profissional-informacoes">
                                                <h3>
                                                    {profissional.nome}
                                                    {profissional.sobrenome
                                                        ? ` ${profissional.sobrenome}`
                                                        : ""}
                                                </h3>

                                                {profissional.especialidade && (
                                                    <p>
                                                        {profissional.especialidade}
                                                    </p>
                                                )}

                                                {profissional.biografia && (
                                                    <p className="profissional-biografia">
                                                        {profissional.biografia}
                                                    </p>
                                                )}

                                                <div className="profissional-avaliacao">
                                                    <span>
                                                        ★{" "}
                                                        {Number(
                                                            profissional.avaliacaoMedia ||
                                                            0
                                                        ).toFixed(1)}
                                                    </span>

                                                    <span>
                                                        (
                                                        {profissional.totalAvaliacoes ||
                                                            0}{" "}
                                                        avaliações)
                                                    </span>
                                                </div>

                                                {profissional.valorPersonalizado !=
                                                    null && (
                                                    <p>
                                                        Valor:{" "}
                                                        <strong>
                                                            {formatarValor(
                                                                profissional.valorPersonalizado
                                                            )}
                                                        </strong>
                                                    </p>
                                                )}

                                                {profissional.duracaoPersonalizada !=
                                                    null && (
                                                    <p>
                                                        Duração:{" "}
                                                        {formatarDuracao(
                                                            profissional.duracaoPersonalizada
                                                        )}
                                                    </p>
                                                )}

                                                {profissional.destaque && (
                                                    <span className="profissional-destaque">
                                                        Profissional em destaque
                                                    </span>
                                                )}
                                            </div>

                                            <button
                                                type="button"
                                                className="profissional-selecionar-btn"
                                                onClick={() =>
                                                    selecionarProfissional(
                                                        profissional
                                                    )
                                                }
                                                aria-pressed={selecionado}
                                            >
                                                {selecionado
                                                    ? "Selecionado"
                                                    : "Escolher profissional"}
                                            </button>
                                        </article>
                                    );
                                })}
                            </div>
                        )}
                </div>
            )}

            {/* Resumo da seleção atual */}
            {servicoSelecionado && profissionalSelecionado && (
                <div className="agendamento-selecao-resumo">
                    <h2>Resumo da sua escolha</h2>

                    <p>
                        <strong>Serviço:</strong>{" "}
                        {servicoSelecionado.nome}
                    </p>

                    <p>
                        <strong>Profissional:</strong>{" "}
                        {profissionalSelecionado.nome}
                        {profissionalSelecionado.sobrenome
                            ? ` ${profissionalSelecionado.sobrenome}`
                            : ""}
                    </p>

                    <p>
                        <strong>Valor:</strong>{" "}
                        {formatarValor(
                            profissionalSelecionado.valorPersonalizado ??
                            servicoSelecionado.valor
                        )}
                    </p>

                    <p>
                        <strong>Duração:</strong>{" "}
                        {formatarDuracao(
                            profissionalSelecionado.duracaoPersonalizada ??
                            servicoSelecionado.duracaoMinutos
                        )}
                    </p>

                    <button
    type="button"
    className="agendamento-continuar-btn"
    onClick={continuarAgendamento}
>
    Continuar agendamento
</button>
                </div>
            )}
        </section>
    );
}

export default BarbeariaPage;
