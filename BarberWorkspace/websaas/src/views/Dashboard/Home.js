
import React from "react";
import { useNavigate } from "react-router-dom";

import "../../assets/css/DashboardPage.css";

export const Home = () => {
    const navigate = useNavigate();

    const atalhos = [
        {
            titulo: "Barbearias",
            descricao: "Gerenciar empresas cadastradas na plataforma.",
            destino: "/barbearias",
            icone: "store"
        },
        {
            titulo: "Planos",
            descricao: "Consultar os planos disponíveis no SaaS.",
            destino: "/planos",
            icone: "workspace_premium"
        },
        {
            titulo: "Assinaturas",
            descricao: "Acompanhar assinaturas e suas faturas.",
            destino: "/assinaturas",
            icone: "subscriptions"
        }
    ];

    return (
        <div className="dashboard-page">

            <header className="dashboard-header">
                <div>
                    <h1>Dashboard</h1>
                    <p>
                        Visão geral e acompanhamento da plataforma BarberManager.
                    </p>
                </div>

                <span className="dashboard-header-status">
                    Painel administrativo SaaS
                </span>
            </header>

            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div>
                        <h2>Indicadores da plataforma</h2>
                        <p>
                            Resumo operacional e financeiro do SaaS.
                        </p>
                    </div>
                </div>

                <div className="dashboard-indicadores">

                    <article className="dashboard-indicador">
                        <div className="dashboard-indicador-topo">
                            <span>Barbearias</span>
                            <span className="material-symbols-rounded">
                                store
                            </span>
                        </div>
                        <strong>—</strong>
                        <small>Aguardando integração com a API</small>
                    </article>

                    <article className="dashboard-indicador">
                        <div className="dashboard-indicador-topo">
                            <span>Assinaturas ativas</span>
                            <span className="material-symbols-rounded">
                                subscriptions
                            </span>
                        </div>
                        <strong>—</strong>
                        <small>Aguardando integração com a API</small>
                    </article>

                    <article className="dashboard-indicador">
                        <div className="dashboard-indicador-topo">
                            <span>Faturas pendentes</span>
                            <span className="material-symbols-rounded">
                                receipt_long
                            </span>
                        </div>
                        <strong>—</strong>
                        <small>Aguardando integração com a API</small>
                    </article>

                    <article className="dashboard-indicador">
                        <div className="dashboard-indicador-topo">
                            <span>Receita recebida</span>
                            <span className="material-symbols-rounded">
                                payments
                            </span>
                        </div>
                        <strong>—</strong>
                        <small>Aguardando integração com a API</small>
                    </article>

                </div>
            </section>

            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div>
                        <h2>Visão financeira e crescimento</h2>
                        <p>
                            Áreas reservadas para os indicadores históricos.
                        </p>
                    </div>
                </div>

                <div className="dashboard-analises">

                    <article className="dashboard-analise-card">
                        <h3>Evolução de assinaturas</h3>
                        <div className="dashboard-placeholder">
                            <span className="material-symbols-rounded">
                                monitoring
                            </span>
                            <p>
                                Gráfico será integrado após a disponibilização
                                dos dados históricos na API.
                            </p>
                        </div>
                    </article>

                    <article className="dashboard-analise-card">
                        <h3>Resumo financeiro</h3>
                        <div className="dashboard-placeholder">
                            <span className="material-symbols-rounded">
                                account_balance
                            </span>
                            <p>
                                Indicadores financeiros serão carregados
                                a partir dos dados consolidados do SaaS.
                            </p>
                        </div>
                    </article>

                </div>
            </section>

            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div>
                        <h2>Acesso rápido</h2>
                        <p>
                            Acesse os principais módulos administrativos.
                        </p>
                    </div>
                </div>

                <div className="dashboard-atalhos">

                    {atalhos.map((atalho) => (
                        <button
                            type="button"
                            className="dashboard-atalho"
                            key={atalho.destino}
                            onClick={() => navigate(atalho.destino)}
                        >
                            <span className="material-symbols-rounded">
                                {atalho.icone}
                            </span>

                            <div>
                                <strong>{atalho.titulo}</strong>
                                <p>{atalho.descricao}</p>
                            </div>

                            <span className="material-symbols-rounded dashboard-atalho-seta">
                                arrow_forward
                            </span>
                        </button>
                    ))}

                </div>
            </section>

        </div>
    );
};
