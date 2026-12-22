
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

function AgendamentoCheckoutPage() {
    const { slug } = useParams();
    const location = useLocation();

    const servico = location.state?.servico;
    const profissional = location.state?.profissional;

    const [dataSelecionada, setDataSelecionada] =
        useState(obterDataLocal);

    const [horarios, setHorarios] = useState([]);
    const [horarioSelecionado, setHorarioSelecionado] =
        useState(null);

    const [carregandoHorarios, setCarregandoHorarios] =
        useState(false);

    const [erroDisponibilidade, setErroDisponibilidade] =
        useState("");

    const valor =
        profissional?.valorPersonalizado ??
        servico?.valor ??
        0;

    const duracao =
        profissional?.duracaoPersonalizada ??
        servico?.duracaoMinutos ??
        0;
const [dadosCliente, setDadosCliente] = useState({
    nomeCompleto: "",
    telefone: "",
    cpf: "",
    email: ""
});

const [dadosClienteValidados, setDadosClienteValidados] =
    useState(false);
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
function atualizarDadosCliente(event) {
    const { name, value } = event.target;

    setDadosCliente((anterior) => ({
        ...anterior,
        [name]: value
    }));

    setDadosClienteValidados(false);
}



function continuarParaVerificacao(event) {
    event.preventDefault();

    const nome = dadosCliente.nomeCompleto.trim();
    const telefone = dadosCliente.telefone.replace(/\D/g, "");
    const cpf = dadosCliente.cpf.replace(/\D/g, "");
    const email = dadosCliente.email.trim();

    if (nome.length < 3) {
        alert("Informe seu nome completo.");
        return;
    }

    if (telefone.length !== 11) {
        alert("Informe um telefone com DDD e 11 dígitos.");
        return;
    }

    if (cpf.length !== 11) {
        alert("Informe um CPF válido.");
        return;
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        alert("Informe um e-mail válido.");
        return;
    }

    setDadosCliente({
        nomeCompleto: nome,
        telefone,
        cpf,
        email
    });

    setDadosClienteValidados(true);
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
                        to={`/b/${encodeURIComponent(slug)}`}
                        className="checkout-btn checkout-btn-primary"
                    >
                        Escolher serviço
                    </Link>
                </div>
            </section>
        );
    }

    const nomeProfissional = [
        profissional.nome,
        profissional.sobrenome
    ].filter(Boolean).join(" ");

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

                <div className="checkout-progresso-item">
                    <span>3</span>
                    <small>Confirmação</small>
                </div>
            </div>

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
                                                selecionado ? "selecionado" : ""
                                            }`}
                                            onClick={() =>
                                                setHorarioSelecionado(horario)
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
                {horarioSelecionado && (
    <div className="checkout-dados-cliente">
        <h2>Seus dados</h2>

        <p>
            Informe seus dados para continuar com o agendamento.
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
            >
                Continuar para verificação
            </button>
        </form>

        {dadosClienteValidados && (
            <div className="checkout-dados-sucesso">
                <strong>Dados preenchidos com sucesso!</strong>

                <p>
                    Próxima etapa: verificar seu número pelo WhatsApp.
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
