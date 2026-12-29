
import { useEffect, useState } from "react";
import { Link, useLocation, useParams } from "react-router-dom";

import BarbeariaPublicaService
    from "../../../services/public/BarbeariaPublicaService";

import "./styles.css";

function obterDataLocal() {
    const hoje = new Date();

    const ano = hoje.getFullYear();
    const mes = String(hoje.getMonth() + 1).padStart(2, "0");
    const dia = String(hoje.getDate()).padStart(2, "0");

    return `${ano}-${mes}-${dia}`;
}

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

    return restante === 0
        ? `${horas}h`
        : `${horas}h ${restante}min`;
}

function formatarHorario(dataHora) {
    return new Intl.DateTimeFormat("pt-BR", {
        hour: "2-digit",
        minute: "2-digit"
    }).format(new Date(dataHora));
}

function formatarDataHora(dataHora) {
    if (!dataHora) {
        return "";
    }

    return new Date(dataHora).toLocaleString("pt-BR");
}

function AgendamentoCheckoutPage() {
    const { slug } = useParams();
    const location = useLocation();

    const servico = location.state?.servico;
    const profissional = location.state?.profissional;

    // Disponibilidade
    const [dataSelecionada, setDataSelecionada] =
        useState(obterDataLocal);

    const [horarios, setHorarios] = useState([]);
    const [horarioSelecionado, setHorarioSelecionado] =
        useState(null);

    const [carregandoHorarios, setCarregandoHorarios] =
        useState(false);

    const [erroDisponibilidade, setErroDisponibilidade] =
        useState("");

    // Dados do cliente
    const [dadosCliente, setDadosCliente] = useState({
        nomeCompleto: "",
        telefone: "",
        cpf: "",
        email: ""
    });

    const [dadosClienteValidados, setDadosClienteValidados] =
        useState(false);

    // Verificação WhatsApp
    const [solicitandoCodigo, setSolicitandoCodigo] =
        useState(false);

    const [desafioVerificacao, setDesafioVerificacao] =
        useState(null);

    const [codigoOtp, setCodigoOtp] = useState("");

    const [confirmandoCodigo, setConfirmandoCodigo] =
        useState(false);

    const [autorizacaoCadastro, setAutorizacaoCadastro] =
        useState(null);

    const [erroCadastro, setErroCadastro] =
        useState("");

    // Resumo
    const valor =
        profissional?.valorPersonalizado ??
        servico?.valor ??
        0;

    const duracao =
        profissional?.duracaoPersonalizada ??
        servico?.duracaoMinutos ??
        0;

    const nomeProfissional = [
        profissional?.nome,
        profissional?.sobrenome
    ].filter(Boolean).join(" ");

    // Consulta disponibilidade
    useEffect(() => {
        if (
            !slug ||
            !servico?.id ||
            !profissional?.id ||
            !dataSelecionada
        ) {
            return;
        }

        const controller = new AbortController();

        async function consultarDisponibilidade() {
            setCarregandoHorarios(true);
            setErroDisponibilidade("");
            setHorarios([]);
            setHorarioSelecionado(null);

            // Uma alteração de data invalida a etapa de confirmação.
            setDesafioVerificacao(null);
            setCodigoOtp("");
            setAutorizacaoCadastro(null);
            setDadosClienteValidados(false);

            try {
                const resultado =
                    await BarbeariaPublicaService.listarDisponibilidade(
                        slug,
                        servico.id,
                        profissional.id,
                        dataSelecionada,
                        controller.signal
                    );

                if (controller.signal.aborted) {
                    return;
                }

                setHorarios(resultado?.horarios ?? []);
            } catch (error) {
                if (controller.signal.aborted) {
                    return;
                }

                setErroDisponibilidade(
                    error.message ||
                    "Não foi possível consultar os horários disponíveis."
                );
            } finally {
                if (!controller.signal.aborted) {
                    setCarregandoHorarios(false);
                }
            }
        }

        consultarDisponibilidade();

        return () => {
            controller.abort();
        };
    }, [
        slug,
        servico?.id,
        profissional?.id,
        dataSelecionada
    ]);

    // Atualização dos dados do cliente
    function atualizarDadosCliente(event) {
        const { name, value } = event.target;

        setDadosCliente((anterior) => ({
            ...anterior,
            [name]: value
        }));

        // Alterar qualquer dado invalida a autorização anterior.
        setDadosClienteValidados(false);
        setDesafioVerificacao(null);
        setCodigoOtp("");
        setAutorizacaoCadastro(null);
        setErroCadastro("");
    }

    // Solicitação do código OTP
    async function continuarParaVerificacao(event) {
        event.preventDefault();

        setErroCadastro("");
        setDadosClienteValidados(false);
        setDesafioVerificacao(null);
        setCodigoOtp("");
        setAutorizacaoCadastro(null);

        const nome = dadosCliente.nomeCompleto.trim();

        const telefoneInformado =
            dadosCliente.telefone.replace(/\D/g, "");

        // Aceita telefone com ou sem o código 55.
        const telefone =
            telefoneInformado.length === 13 &&
            telefoneInformado.startsWith("55")
                ? telefoneInformado.slice(2)
                : telefoneInformado;

        const cpf = dadosCliente.cpf.replace(/\D/g, "");
        const email = dadosCliente.email.trim();

        if (nome.length < 3) {
            setErroCadastro("Informe seu nome completo.");
            return;
        }

        if (telefone.length !== 11) {
            setErroCadastro(
                "Informe um telefone celular com DDD e 11 dígitos."
            );
            return;
        }

        if (telefone[2] !== "9") {
            setErroCadastro(
                "Informe um número de celular brasileiro válido."
            );
            return;
        }

        if (cpf.length !== 11) {
            setErroCadastro("Informe um CPF válido.");
            return;
        }

        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
            setErroCadastro("Informe um e-mail válido.");
            return;
        }

        if (!slug) {
            setErroCadastro(
                "Não foi possível identificar a barbearia."
            );
            return;
        }

        const dadosNormalizados = {
            nomeCompleto: nome,
            telefone,
            cpf,
            email
        };

        setDadosCliente(dadosNormalizados);

        try {
            setSolicitandoCodigo(true);

            const resultado =
                await BarbeariaPublicaService.solicitarVerificacaoCadastro(
                    slug,
                    telefone
                );

            if (!resultado?.desafioId) {
                throw new Error(
                    "A API não retornou os dados da verificação."
                );
            }

            setDesafioVerificacao(resultado);
            setDadosClienteValidados(true);

        } catch (error) {
            setErroCadastro(
                error.message ||
                "Não foi possível enviar o código pelo WhatsApp."
            );
        } finally {
            setSolicitandoCodigo(false);
        }
    }

    // Confirmação do código OTP
    async function confirmarCodigoVerificacao(event) {
        event.preventDefault();

        setErroCadastro("");

        if (!desafioVerificacao?.desafioId) {
            setErroCadastro(
                "Solicite um código de verificação antes de continuar."
            );
            return;
        }

        if (!/^\d{6}$/.test(codigoOtp)) {
            setErroCadastro(
                "Informe o código de verificação com seis dígitos."
            );
            return;
        }

        try {
            setConfirmandoCodigo(true);

            const resultado =
                await BarbeariaPublicaService.confirmarVerificacaoCadastro(
                    slug,
                    desafioVerificacao.desafioId,
                    codigoOtp
                );

            if (!resultado?.emitida || !resultado?.token) {
                const mensagens = {
                    CodigoInvalido:
                        "Código de verificação inválido.",

                    CodigoExpirado:
                        "O código de verificação expirou.",

                    DesafioExpirado:
                        "A verificação expirou. Solicite outro código.",

                    DesafioBloqueado:
                        "O desafio foi bloqueado.",

                    AutorizacaoJaEmitida:
                        "Já existe uma autorização emitida para esta verificação.",

                    ConfirmacaoExpirada:
                        "A confirmação expirou. Solicite uma nova verificação."
                };

                throw new Error(
                    mensagens[resultado?.status] ||
                    "Não foi possível confirmar o código."
                );
            }

            // O token permanece somente em memória.
            setAutorizacaoCadastro({
                token: resultado.token,
                expiraEmUtc: resultado.expiraEmUtc
            });

            setCodigoOtp("");

        } catch (error) {
            setErroCadastro(
                error.message ||
                "Não foi possível confirmar o código."
            );
        } finally {
            setConfirmandoCodigo(false);
        }
    }

    // Seleção de horário
    function selecionarHorario(horario) {
        setHorarioSelecionado(horario);
        setErroCadastro("");

        // O desafio e a autorização anteriores não podem ser reutilizados.
        setDesafioVerificacao(null);
        setCodigoOtp("");
        setAutorizacaoCadastro(null);
        setDadosClienteValidados(false);
    }

    if (!servico || !profissional) {
        return (
            <section className="checkout-publico">
                <div className="checkout-estado">
                    <h1>Vamos começar seu agendamento</h1>

                    <p>
                        Primeiro, escolha um serviço e um profissional
                        na página da barbearia.
                    </p>

                    <Link
                        to={`/b/${encodeURIComponent(slug || "")}`}
                        className="checkout-btn checkout-btn-primary"
                    >
                        Escolher serviço
                    </Link>
                </div>
            </section>
        );
    }

    return (
        <section className="checkout-publico">
            <header className="checkout-header">
                <Link
                    to={`/b/${encodeURIComponent(slug)}`}
                    className="checkout-voltar"
                >
                    ← Voltar para a barbearia
                </Link>

                <h1>Agendamento online</h1>

                <p>
                    Escolha a data e o horário para seu atendimento.
                </p>
            </header>

            {/* Progresso */}
            <div className="checkout-progresso">
                <div className="checkout-progresso-item ativo">
                    <span>1</span>
                    <small>Escolhas</small>
                </div>

                <div className="checkout-progresso-linha" />

                <div className="checkout-progresso-item ativo">
                    <span>2</span>
                    <small>Data e horário</small>
                </div>

                <div className="checkout-progresso-linha" />

                <div
                    className={`checkout-progresso-item ${
                        desafioVerificacao ? "ativo" : ""
                    }`}
                >
                    <span>3</span>
                    <small>Confirmação</small>
                </div>
            </div>

            {/* Resumo */}
            <div className="checkout-resumo">
                <h2>Resumo da sua escolha</h2>

                <div className="checkout-resumo-item">
                    <span>Serviço</span>
                    <strong>{servico.nome}</strong>
                </div>

                <div className="checkout-resumo-item">
                    <span>Profissional</span>
                    <strong>{nomeProfissional}</strong>
                </div>

                <div className="checkout-resumo-item">
                    <span>Duração estimada</span>
                    <strong>{formatarDuracao(duracao)}</strong>
                </div>

                <div className="checkout-resumo-total">
                    <span>Valor estimado</span>
                    <strong>{formatarValor(valor)}</strong>
                </div>
            </div>

            {/* Disponibilidade */}
            <div className="checkout-disponibilidade">
                <h2>Escolha uma data</h2>

                <div className="checkout-data-container">
                    <label htmlFor="dataAgendamento">
                        Data do atendimento
                    </label>

                    <input
                        id="dataAgendamento"
                        type="date"
                        min={obterDataLocal()}
                        value={dataSelecionada}
                        onChange={(event) =>
                            setDataSelecionada(event.target.value)
                        }
                    />
                </div>

                <div className="checkout-horarios">
                    <h3>Horários disponíveis</h3>

                    {carregandoHorarios && (
                        <p className="checkout-status">
                            Consultando disponibilidade...
                        </p>
                    )}

                    {!carregandoHorarios && erroDisponibilidade && (
                        <p className="checkout-erro">
                            {erroDisponibilidade}
                        </p>
                    )}

                    {!carregandoHorarios &&
                        !erroDisponibilidade &&
                        horarios.length === 0 && (
                            <p className="checkout-status">
                                Não existem horários disponíveis para
                                esta data. Escolha outro dia.
                            </p>
                        )}

                    {!carregandoHorarios &&
                        !erroDisponibilidade &&
                        horarios.length > 0 && (
                            <div className="checkout-horarios-grid">
                                {horarios.map((horario, index) => {
                                    const selecionado =
                                        horarioSelecionado?.dataHoraInicio ===
                                        horario.dataHoraInicio;

                                    return (
                                        <button
                                            key={`${horario.dataHoraInicio}-${index}`}
                                            type="button"
                                            className={`checkout-horario ${
                                                selecionado
                                                    ? "selecionado"
                                                    : ""
                                            }`}
                                            onClick={() =>
                                                selecionarHorario(horario)
                                            }
                                        >
                                            {formatarHorario(
                                                horario.dataHoraInicio
                                            )}
                                        </button>
                                    );
                                })}
                            </div>
                        )}
                </div>

                {horarioSelecionado && (
                    <div className="checkout-horario-selecionado">
                        <strong>Horário selecionado</strong>

                        <span>
                            {formatarHorario(
                                horarioSelecionado.dataHoraInicio
                            )}
                        </span>
                    </div>
                )}

                {/* Dados do cliente */}
                {horarioSelecionado && (
                    <div className="checkout-dados-cliente">
                        <h2>Seus dados</h2>

                        <p>
                            Informe seus dados para continuar com
                            o agendamento.
                        </p>

                        <form onSubmit={continuarParaVerificacao}>
                            <div className="checkout-form-grid">
                                <div className="checkout-campo checkout-campo-completo">
                                    <label htmlFor="nomeCompleto">
                                        Nome completo
                                    </label>

                                    <input
                                        id="nomeCompleto"
                                        name="nomeCompleto"
                                        type="text"
                                        maxLength={150}
                                        autoComplete="name"
                                        placeholder="Digite seu nome completo"
                                        value={dadosCliente.nomeCompleto}
                                        onChange={atualizarDadosCliente}
                                        required
                                    />
                                </div>

                                <div className="checkout-campo">
                                    <label htmlFor="telefone">
                                        WhatsApp
                                    </label>

                                    <input
                                        id="telefone"
                                        name="telefone"
                                        type="tel"
                                        inputMode="numeric"
                                        maxLength={15}
                                        autoComplete="tel"
                                        placeholder="(51) 99999-9999"
                                        value={dadosCliente.telefone}
                                        onChange={atualizarDadosCliente}
                                        required
                                    />
                                </div>

                                <div className="checkout-campo">
                                    <label htmlFor="cpf">
                                        CPF
                                    </label>

                                    <input
                                        id="cpf"
                                        name="cpf"
                                        type="text"
                                        inputMode="numeric"
                                        maxLength={14}
                                        placeholder="000.000.000-00"
                                        value={dadosCliente.cpf}
                                        onChange={atualizarDadosCliente}
                                        required
                                    />
                                </div>

                                <div className="checkout-campo checkout-campo-completo">
                                    <label htmlFor="email">
                                        E-mail
                                    </label>

                                    <input
                                        id="email"
                                        name="email"
                                        type="email"
                                        maxLength={254}
                                        autoComplete="email"
                                        placeholder="seuemail@exemplo.com"
                                        value={dadosCliente.email}
                                        onChange={atualizarDadosCliente}
                                        required
                                    />
                                </div>
                            </div>

                            <button
                                type="submit"
                                className="checkout-continuar-btn"
                                disabled={solicitandoCodigo}
                            >
                                {solicitandoCodigo
                                    ? "Enviando código..."
                                    : desafioVerificacao
                                        ? "Enviar código novamente"
                                        : "Enviar código pelo WhatsApp"}
                            </button>
                        </form>

                        {/* Erros de cadastro e verificação */}
                        {erroCadastro && (
                            <div
                                className="checkout-cadastro-erro"
                                role="alert"
                            >
                                {erroCadastro}
                            </div>
                        )}

                        {/* Código solicitado */}
                        {dadosClienteValidados &&
                            desafioVerificacao && (
                                <div className="checkout-dados-sucesso">
                                    <strong>
                                        Código solicitado com sucesso!
                                    </strong>

                                    <p>
                                        Enviamos um código de verificação
                                        para o WhatsApp informado.
                                    </p>

                                    <p>
                                        O código expira em:{" "}
                                        {formatarDataHora(
                                            desafioVerificacao.expiraEmUtc
                                        )}
                                    </p>

                                    <p>
                                        Novo envio disponível em:{" "}
                                        {formatarDataHora(
                                            desafioVerificacao.proximoReenvioEmUtc
                                        )}
                                    </p>
                                </div>
                            )}

                        {/* Formulário de confirmação OTP */}
                        {dadosClienteValidados &&
                            desafioVerificacao &&
                            !autorizacaoCadastro && (
                                <form
                                    className="checkout-otp-form"
                                    onSubmit={confirmarCodigoVerificacao}
                                >
                                    <div className="checkout-campo">
                                        <label htmlFor="codigoOtp">
                                            Código recebido pelo WhatsApp
                                        </label>

                                        <input
                                            id="codigoOtp"
                                            name="codigoOtp"
                                            type="text"
                                            inputMode="numeric"
                                            autoComplete="one-time-code"
                                            maxLength={6}
                                            placeholder="Digite os 6 dígitos"
                                            value={codigoOtp}
                                            onChange={(event) =>
                                                setCodigoOtp(
                                                    event.target.value
                                                        .replace(/\D/g, "")
                                                        .slice(0, 6)
                                                )
                                            }
                                            required
                                        />
                                    </div>

                                    <button
                                        type="submit"
                                        className="checkout-continuar-btn"
                                        disabled={
                                            confirmandoCodigo ||
                                            codigoOtp.length !== 6
                                        }
                                    >
                                        {confirmandoCodigo
                                            ? "Validando código..."
                                            : "Confirmar código"}
                                    </button>
                                </form>
                            )}

                        {/* Confirmação concluída */}
                        {autorizacaoCadastro && (
                            <div className="checkout-dados-sucesso">
                                <strong>
                                    WhatsApp confirmado com sucesso!
                                </strong>

                                <p>
                                    Sua verificação foi concluída.
                                    Agora podemos prosseguir com seu cadastro.
                                </p>

                                <p>
                                    Autorização válida até:{" "}
                                    {formatarDataHora(
                                        autorizacaoCadastro.expiraEmUtc
                                    )}
                                </p>
                            </div>
                        )}
                    </div>
                )}
            </div>
        </section>
    );
}

export default AgendamentoCheckoutPage;
