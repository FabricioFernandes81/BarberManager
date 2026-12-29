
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

    const [etapaCheckout, setEtapaCheckout] = useState(1);

const [cadastrandoCliente, setCadastrandoCliente] =
    useState(false);

const [resultadoCadastro, setResultadoCadastro] =
    useState(null);

  const [tokenAutorizacaoAgendamento, setTokenAutorizacaoAgendamento] =
    useState(null);

const [resultadoAgendamento, setResultadoAgendamento] =
    useState(null);  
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
            setTokenAutorizacaoAgendamento(null);
            setResultadoAgendamento(null);
            setResultadoCadastro(null);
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
        setEtapaCheckout(2);
        setResultadoCadastro(null);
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
            setEtapaCheckout(3);
setResultadoCadastro(null);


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
    setDesafioVerificacao(null);
    setCodigoOtp("");
    setAutorizacaoCadastro(null);
    setDadosClienteValidados(false);
    setResultadoCadastro(null);

    setEtapaCheckout(2);
}



async function finalizarCadastroPublico() {
    setErroCadastro("");

    let tokenAgendamento = tokenAutorizacaoAgendamento;

    try {
        setCadastrandoCliente(true);

        // 1. Validar a seleção.

        if (
            !servico?.id ||
            !profissional?.id ||
            !horarioSelecionado?.dataHoraInicio
        ) {
            throw new Error(
                "Selecione um serviço, profissional e horário."
            );
        }

        // 2. Se o cadastro ainda não foi realizado,
        // utilizar a autorização OTP para cadastrar o cliente.

        if (!resultadoCadastro) {
            if (!autorizacaoCadastro?.token) {
                throw new Error(
                    "A autorização do cadastro não foi encontrada. " +
                    "Confirme seu WhatsApp novamente."
                );
            }

            if (
                autorizacaoCadastro.expiraEmUtc &&
                new Date(autorizacaoCadastro.expiraEmUtc).getTime()
                    <= Date.now()
            ) {
                setAutorizacaoCadastro(null);

                throw new Error(
                    "A autorização expirou. Realize novamente a verificação."
                );
            }

            const cadastro =
                await BarbeariaPublicaService.cadastrarClientePublico(
                    slug,
                    {
                        nomeCompleto:
                            dadosCliente.nomeCompleto.trim(),

                        telefone: dadosCliente.telefone,

                        cpf: dadosCliente.cpf.replace(/\D/g, ""),

                        email: dadosCliente.email.trim(),

                        tokenAutorizacaoPublica:
                            autorizacaoCadastro.token,

                        servicoId: servico.id,

                        profissionalId: profissional.id,

                        dataHoraInicio:
                            horarioSelecionado.dataHoraInicio
                    }
                );

            if (!cadastro?.sucesso) {
                throw new Error(
                    cadastro?.mensagem ||
                    "Não foi possível concluir o cadastro."
                );
            }

            if (!cadastro?.tokenAutorizacaoAgendamento) {
                throw new Error(
                    "O cadastro foi concluído, mas a API não retornou " +
                    "a autorização do agendamento."
                );
            }

            // O cadastro foi concluído.
            // Guardar a autorização temporária para a próxima operação.

            setResultadoCadastro(cadastro);

            tokenAgendamento =
                cadastro.tokenAutorizacaoAgendamento;

            setTokenAutorizacaoAgendamento(tokenAgendamento);

            setAutorizacaoCadastro(null);
        }

        // 3. Validar a autorização do agendamento.

        if (!tokenAgendamento) {
            throw new Error(
                "Autorização de agendamento não encontrada."
            );
        }

        // 4. Criar o agendamento na API Cliente.

        const agendamento =
            await BarbeariaPublicaService.criarAgendamentoPublico(
                slug,
                {
                    tokenAutorizacaoAgendamento: tokenAgendamento,
                    observacoes: null
                }
            );

        if (!agendamento?.id) {
            throw new Error(
                "A API não confirmou a criação do agendamento."
            );
        }

        // 5. Finalizar o fluxo.

        setResultadoAgendamento(agendamento);

        setTokenAutorizacaoAgendamento(null);

        setEtapaCheckout(4);

    } catch (error) {
        setErroCadastro(
            error.message ||
            "Não foi possível concluir o agendamento."
        );
    } finally {
        setCadastrandoCliente(false);
    }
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
            
{/* Progresso */}
<div className="checkout-progresso">
    {[
        { numero: 1, titulo: "Horário" },
        { numero: 2, titulo: "Seus dados" },
        { numero: 3, titulo: "Verificação" }
    ].map((item, index) => (
        <div className="checkout-progresso-grupo" key={item.numero}>
            <div
                className={`checkout-progresso-item ${
                    etapaCheckout >= item.numero ? "ativo" : ""
                }`}
            >
                <span>
                    {etapaCheckout > item.numero ? "✓" : item.numero}
                </span>

                <small>{item.titulo}</small>
            </div>

            {index < 2 && (
                <div
                    className={`checkout-progresso-linha ${
                        etapaCheckout > item.numero ? "concluida" : ""
                    }`}
                />
            )}
        </div>
    ))}
</div>

{/* Resumo da escolha: permanece visível */}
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

    {horarioSelecionado && (
        <div className="checkout-resumo-item">
            <span>Horário</span>
            <strong>
                {formatarDataHora(
                    horarioSelecionado.dataHoraInicio
                )}
            </strong>
        </div>
    )}

    <div className="checkout-resumo-total">
        <span>Valor estimado</span>
        <strong>{formatarValor(valor)}</strong>
    </div>
</div>

<div className="checkout-etapas-container">

    {/* ETAPA 1 - HORÁRIO */}
    {etapaCheckout === 1 && (
        <div className="checkout-etapa">
            <div className="checkout-etapa-header">
                <span className="checkout-etapa-numero">01</span>

                <div>
                    <h2>Escolha seu horário</h2>
                    <p>
                        Selecione a data e um horário disponível
                        para seu atendimento.
                    </p>
                </div>
            </div>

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

            <div className="checkout-etapa-acoes">
                <button
                    type="button"
                    className="checkout-continuar-btn"
                    disabled={
                        !horarioSelecionado ||
                        carregandoHorarios
                    }
                    onClick={() => setEtapaCheckout(2)}
                >
                    Continuar para meus dados
                </button>
            </div>
        </div>
    )}

    {/* ETAPA 2 - DADOS DO CLIENTE */}
    {etapaCheckout === 2 && (
        <div className="checkout-etapa">
            <div className="checkout-etapa-header">
                <span className="checkout-etapa-numero">02</span>

                <div>
                    <h2>Seus dados</h2>
                    <p>
                        Informe seus dados para receber o código
                        de confirmação pelo WhatsApp.
                    </p>
                </div>
            </div>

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

                {erroCadastro && (
                    <div
                        className="checkout-cadastro-erro"
                        role="alert"
                    >
                        {erroCadastro}
                    </div>
                )}

                <div className="checkout-etapa-acoes">
                    <button
                        type="button"
                        className="checkout-voltar-etapa"
                        onClick={() => setEtapaCheckout(1)}
                    >
                        Voltar ao horário
                    </button>

                    <button
                        type="submit"
                        className="checkout-continuar-btn"
                        disabled={solicitandoCodigo}
                    >
                        {solicitandoCodigo
                            ? "Enviando código..."
                            : "Enviar código pelo WhatsApp"}
                    </button>
                </div>
            </form>
        </div>
    )}

    {/* ETAPA 3 - VERIFICAÇÃO E CADASTRO */}
   
{/* ETAPA 3 - VERIFICAÇÃO E CADASTRO */}
{etapaCheckout === 3 && (
    <div className="checkout-etapa">
        <div className="checkout-etapa-header">
            <span className="checkout-etapa-numero">03</span>

            <div>
                <h2>Confirme seu WhatsApp</h2>
                <p>
                    Digite o código de seis dígitos enviado
                    para seu telefone.
                </p>
            </div>
        </div>

        {/* Confirmação do envio do OTP */}
        {desafioVerificacao && (
            <div className="checkout-dados-sucesso">
                <strong>Código solicitado com sucesso!</strong>

                <p>
                    Enviamos um código para o WhatsApp informado.
                </p>

                {desafioVerificacao.expiraEmUtc && (
                    <p>
                        Expira em:{" "}
                        {formatarDataHora(
                            desafioVerificacao.expiraEmUtc
                        )}
                    </p>
                )}
            </div>
        )}

        {/* Campo para digitar e confirmar o OTP */}
        {desafioVerificacao && !autorizacaoCadastro && (
            <form onSubmit={confirmarCodigoVerificacao}>
                <div className="checkout-campo checkout-otp-campo">
                    <label htmlFor="codigoOtp">
                        Código de verificação
                    </label>

                    <input
                        id="codigoOtp"
                        name="codigoOtp"
                        type="text"
                        inputMode="numeric"
                        autoComplete="one-time-code"
                        maxLength={6}
                        placeholder="000000"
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

        {/* WhatsApp confirmado */}
        {autorizacaoCadastro && !resultadoCadastro && (
            <div className="checkout-autorizacao">
                <div className="checkout-autorizacao-icone">
                    ✓
                </div>

                <h3>WhatsApp confirmado!</h3>

               <p>
                    Sua identidade foi verificada.
                    Agora vamos enviar sua solicitação de agendamento
                    para a barbearia.
                </p>

                <button
                    type="button"
                    className="checkout-continuar-btn"
                    disabled={cadastrandoCliente}
                    onClick={finalizarCadastroPublico}
                >
                    {cadastrandoCliente
                        ? "Concluindo agendamento..."
                        : "Solicitar agendamento"}
                </button>
            </div>
        )}

        {/* Cadastro concluído, mas agendamento pendente */}
        {resultadoCadastro && tokenAutorizacaoAgendamento && (
            <div className="checkout-autorizacao">
                <h3>Cadastro concluído!</h3>

              <p>
    Seu cadastro foi concluído. Estamos finalizando
    sua solicitação de agendamento.
</p>

                <button
                    type="button"
                    className="checkout-continuar-btn"
                    disabled={cadastrandoCliente}
                    onClick={finalizarCadastroPublico}
                >
                    {cadastrandoCliente
                        ? "Confirmando horário..."
                        : "Tentar confirmar agendamento"}
                </button>
            </div>
        )}

        {/* Mensagem de erro */}
        {erroCadastro && (
            <div
                className="checkout-cadastro-erro"
                role="alert"
            >
                {erroCadastro}
            </div>
        )}
    </div>
)}

    
{/* ETAPA 4 - AGENDAMENTO CONFIRMADO */}

{/* ETAPA 4 - RESULTADO DO AGENDAMENTO */}

{etapaCheckout === 4 && resultadoAgendamento && (() => {
    const status = String(
        resultadoAgendamento.status || ""
    ).toLowerCase();

    const confirmado = status === "confirmado";
    const pendente = status === "pendente";

    const titulo = confirmado
        ? "Agendamento confirmado!"
        : pendente
            ? "Solicitação recebida!"
            : "Agendamento registrado";

    const mensagem = confirmado
        ? "Seu horário foi confirmado pela barbearia."
        : pendente
            ? "Sua solicitação foi enviada. Aguarde a confirmação da barbearia."
            : "Seu agendamento foi registrado. Consulte a barbearia para obter mais informações.";

    return (
        <div className="checkout-etapa checkout-etapa-finalizada">

            <div className="checkout-autorizacao-icone">
                {confirmado ? "✓" : pendente ? "⌛" : "i"}
            </div>

            <h2>{titulo}</h2>

            <p>{mensagem}</p>

            <div className="checkout-dados-sucesso">
                <strong>Dados do atendimento</strong>

                <p>
                    Serviço: {servico.nome}
                </p>

                <p>
                    Profissional: {nomeProfissional}
                </p>

                <p>
                    Data e horário:{" "}
                    {formatarDataHora(
                        resultadoAgendamento.dataHoraInicio
                    )}
                </p>

                <p>
                    Valor:{" "}
                    {formatarValor(resultadoAgendamento.valorTotal)}
                </p>

                <p>
                    Status: {resultadoAgendamento.status}
                </p>

                <p>
                    Código do agendamento: {resultadoAgendamento.id}
                </p>
            </div>

            {pendente && (
                <div className="checkout-aviso-agendamento">
                    <strong>Aguardando confirmação</strong>

                    <p>
                        A barbearia analisará sua solicitação.
                        Você receberá uma mensagem pelo WhatsApp
                        quando o horário for confirmado.
                    </p>
                </div>
            )}

            {confirmado && (
                <p>
                    Você receberá as informações e os lembretes
                    pelo WhatsApp, conforme a programação da barbearia.
                </p>
            )}

            <Link
                to={`/b/${encodeURIComponent(slug)}`}
                className="checkout-btn checkout-btn-primary"
            >
                Voltar para a barbearia
            </Link>

        </div>
    );
})()}



</div>

        </section>
    );
}

export default AgendamentoCheckoutPage;
