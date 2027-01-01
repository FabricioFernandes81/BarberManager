import { Link, useParams } from "react-router-dom";

import "./DetalhesAgendamentoPage.css";

function DetalhesAgendamentoPage() {
    const { id } = useParams();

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
                        Visualização das informações do atendimento.
                    </p>
                </div>
            </header>

            <section className="wb-agendamento-detalhes-conteudo">
                <div className="wb-agendamento-detalhes-card">
                    <span className="material-symbols-rounded">
                        event
                    </span>

                    <h2>Agendamento</h2>

                    <p>
                        Identificador: {id}
                    </p>

                    <small>
                        As informações serão carregadas na próxima etapa.
                    </small>
                </div>
            </section>

        </div>
    );
}

export default DetalhesAgendamentoPage;