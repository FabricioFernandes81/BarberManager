
import { Link, useLocation, useParams } from "react-router-dom";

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

    return restante === 0
        ? `${horas}h`
        : `${horas}h ${restante}min`;
}

function AgendamentoCheckoutPage() {
    const { slug } = useParams();
    const location = useLocation();

    const servico = location.state?.servico;
    const profissional = location.state?.profissional;

    const valor =
        profissional?.valorPersonalizado ??
        servico?.valor ??
        0;

    const duracao =
        profissional?.duracaoPersonalizada ??
        servico?.duracaoMinutos ??
        0;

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
                    Estamos preparando seu agendamento.
                </p>
            </header>

            <div className="checkout-progresso">
                <div className="checkout-progresso-item ativo">
                    <span>1</span>
                    <small>Escolhas</small>
                </div>

                <div className="checkout-progresso-linha" />

                <div className="checkout-progresso-item">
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

            <div className="checkout-proxima-etapa">
                <h2>Próxima etapa</h2>

                <p>
                    Agora vamos consultar a disponibilidade real
                    da agenda para você escolher uma data e horário.
                </p>

                <span className="checkout-em-desenvolvimento">
                    Seleção de data e horário será integrada na próxima etapa.
                </span>
            </div>
        </section>
    );
}

export default AgendamentoCheckoutPage;
