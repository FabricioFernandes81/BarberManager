
import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";

import { ObterResumoDashboard, ObterHistoricoDashboard } from "../../action/action.Dashboard";
import "../../assets/css/DashboardPage.css";

const formatarMoeda = (valor) => {
    return new Intl.NumberFormat("pt-BR", {
        style: "currency",
        currency: "BRL"
    }).format(valor ?? 0);
};



const formatarDataHora = (data) => {
    if (!data) return "Aguardando atualização";

    const dataConvertida = new Date(data);

    if (Number.isNaN(dataConvertida.getTime())) {
        return "Data de atualização indisponível";
    }

    return new Intl.DateTimeFormat("pt-BR", {
        dateStyle: "short",
        timeStyle: "medium"
    }).format(dataConvertida);
};


const formatarPercentual = (valor) => {
    if (valor === null || valor === undefined) {
        return "Sem comparação";
    }

    const sinal = valor > 0 ? "+" : "";

    return `${sinal}${valor.toFixed(2).replace(".", ",")}%`;
};

export const Home = () => {
    const navigate = useNavigate();
    const dispatch = useDispatch();
    const [periodoHistorico, setPeriodoHistorico] = useState(12);
    const {
        resumo,
        historico,
        loading,
        loadingHistorico,
        error,
        errorHistorico
    } = useSelector(state => state.Dashboard);

    // Carrega o resumo apenas na montagem da tela.
    useEffect(() => {
        dispatch(ObterResumoDashboard());
    }, [dispatch]);

    // Atualiza o histórico quando o período selecionado mudar.
    useEffect(() => {
        dispatch(ObterHistoricoDashboard(periodoHistorico));
    }, [dispatch, periodoHistorico]);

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


    const indicadores = [
        {
            titulo: "Barbearias",
            icone: "store",
            valor: resumo?.totalEmpresas,
            descricao: resumo
                ? `${resumo.empresasAtivas ?? 0} ativas`
                : "Total de empresas cadastradas",
            detalhe: resumo
                ? `${resumo.empresasSuspensas ?? 0} suspensas • ${resumo.empresasInativas ?? 0} inativas`
                : null
        },
        {
            titulo: "Assinaturas ativas",
            icone: "subscriptions",
            valor: resumo?.assinaturasAtivas,
            descricao: resumo
                ? `${resumo.totalAssinaturas ?? 0} assinaturas no total`
                : "Assinaturas da plataforma",
           detalhe: resumo
    ? `${resumo.assinaturasPendentes ?? 0} pendentes • ${resumo.assinaturasSuspensas ?? 0} suspensas • ${resumo.assinaturasInadimplentes ?? 0} inadimplentes • ${resumo.assinaturasCanceladas ?? 0} canceladas • ${resumo.assinaturasExpiradas ?? 0} expiradas`
    : null
        },
        {
            titulo: "Faturas pendentes",
            icone: "receipt_long",
            valor: resumo?.faturasPendentes,
            descricao: resumo
                ? `${resumo.faturasVencidas ?? 0} faturas vencidas`
                : "Faturas aguardando pagamento",
            detalhe: resumo
                ? `${resumo.faturasEmProcessamento ?? 0} em processamento • ${resumo.faturasComFalha ?? 0} com falha`
                : null
        },
        {
            titulo: "Receita recebida no mês",
            icone: "payments",
            valor: resumo
                ? formatarMoeda(resumo.receitaRecebidaMes)
                : null,
            descricao: resumo
                ? `${resumo.faturasPagasMes ?? 0} faturas pagas no mês`
                : "Receita de faturas pagas",
            detalhe: "Valores referentes ao mês corrente"
        },
        {
            titulo: "Variação da receita",
            icone: "trending_up",
            valor: resumo
                ? formatarPercentual(resumo.variacaoReceitaPercentual)
                : null,
            descricao: resumo?.variacaoReceitaPercentual == null
                ? "Sem histórico comparativo"
                : resumo.variacaoReceitaPercentual > 0
                    ? "Crescimento em relação ao mês anterior"
                    : resumo.variacaoReceitaPercentual < 0
                        ? "Redução em relação ao mês anterior"
                        : "Receita estável em relação ao mês anterior",
            detalhe: resumo
                ? `Mês anterior: ${formatarMoeda(resumo.receitaRecebidaMesAnterior)}`
                : null,
            classeValor: resumo?.variacaoReceitaPercentual > 0
                ? "dashboard-valor-positivo"
                : resumo?.variacaoReceitaPercentual < 0
                    ? "dashboard-valor-negativo"
                    : "dashboard-valor-neutro"
        },
        {
            titulo: "Taxa de inadimplência",
            icone: "warning",
            valor: resumo
                ? `${(resumo.taxaInadimplenciaPercentual ?? 0)
                    .toFixed(2).replace(".", ",")}%`
                : null,
            descricao: "Percentual de assinaturas inadimplentes",
            detalhe: resumo
                ? `${resumo.assinaturasInadimplentes ?? 0} inadimplentes de ${resumo.assinaturasBaseInadimplencia ?? 0} assinaturas consideradas`
                : null,
            classeValor: "dashboard-valor-inadimplencia"
        }

    ];

    const GraficoAssinaturas = ({ meses }) => {
        if (!meses?.length) {
            return <p className="dashboard-grafico-vazio">
                Nenhum dado histórico disponível.
            </p>;
        }

        const largura = 600;
        const altura = 220;
        const margem = 35;
        const areaLargura = largura - margem * 2;
        const areaAltura = 150;

        const maximo = Math.max(
            1,
            ...meses.map(x => Math.max(
                x.novasAssinaturas ?? 0,
                x.cancelamentos ?? 0
            ))
        );

        const obterPontos = (campo) =>
            meses.map((item, index) => {
                const x = margem +
                    (index / Math.max(meses.length - 1, 1)) * areaLargura;

                const y = margem + areaAltura -
                    ((item[campo] ?? 0) / maximo) * areaAltura;

                return `${x},${y}`;
            }).join(" ");

        return (
            <div className="dashboard-grafico">
                <div className="dashboard-legenda">
                    <span>
                        <i className="dashboard-legenda-novas" />
                        Novas assinaturas
                    </span>
                    <span>
                        <i className="dashboard-legenda-cancelamentos" />
                        Cancelamentos
                    </span>
                </div>

                <div className="dashboard-grafico-scroll">
                    <svg
                        viewBox={`0 0 ${largura} ${altura}`}
                        role="img"
                        aria-label="Evolução mensal de novas assinaturas e cancelamentos"
                    >
                        {[0, 1, 2, 3].map(n => {
                            const y = margem + n * (areaAltura / 3);

                            return (
                                <line
                                    key={n}
                                    x1={margem}
                                    y1={y}
                                    x2={largura - margem}
                                    y2={y}
                                    className="dashboard-grade"
                                />
                            );
                        })}

                        <polyline
                            points={obterPontos("novasAssinaturas")}
                            className="dashboard-linha-novas"
                        />

                        <polyline
                            points={obterPontos("cancelamentos")}
                            className="dashboard-linha-cancelamentos"
                        />

                        {meses.map((item, index) => {
                            const x = margem +
                                (index / Math.max(meses.length - 1, 1)) * areaLargura;

                            const yNovas = margem + areaAltura -
                                ((item.novasAssinaturas ?? 0) / maximo) * areaAltura;

                            const yCancelamentos = margem + areaAltura -
                                ((item.cancelamentos ?? 0) / maximo) * areaAltura;

                            const rotulo =
                                `${String(item.mes).padStart(2, "0")}/${String(item.ano).slice(-2)}`;
                            return (
                                <g key={`${item.ano}-${item.mes}`}>
                                    <circle
                                        cx={x}
                                        cy={yNovas}
                                        r="4"
                                        className="dashboard-ponto-novas"
                                    />
                                    <circle
                                        cx={x}
                                        cy={yCancelamentos}
                                        r="4"
                                        className="dashboard-ponto-cancelamentos"
                                    />
                                    <text
                                        x={x}
                                        y={altura - 12}
                                        textAnchor="middle"
                                        className="dashboard-eixo-label"
                                    >
                                        {rotulo}
                                    </text>
                                </g>
                            );
                        })}
                    </svg>
                </div>
            </div>
        );
    };

    const GraficoReceita = ({ meses }) => {
        if (!meses?.length) {
            return <p className="dashboard-grafico-vazio">
                Nenhum dado financeiro disponível.
            </p>;
        }

        const largura = 600;
        const altura = 220;
        const margem = 35;
        const areaAltura = 150;
        const areaLargura = largura - margem * 2;

        const maximo = Math.max(
            1,
            ...meses.map(x => x.receitaRecebida ?? 0)
        );

        const espaco = areaLargura / meses.length;
        const larguraBarra = Math.min(26, espaco * 0.55);

        return (
            <div className="dashboard-grafico">
                <div className="dashboard-grafico-scroll">
                    <svg
                        viewBox={`0 0 ${largura} ${altura}`}
                        role="img"
                        aria-label="Receita mensal recebida em reais"
                    >
                        {[0, 1, 2, 3].map(n => {
                            const y = margem + n * (areaAltura / 3);

                            return (
                                <line
                                    key={n}
                                    x1={margem}
                                    y1={y}
                                    x2={largura - margem}
                                    y2={y}
                                    className="dashboard-grade"
                                />
                            );
                        })}

                        {meses.map((item, index) => {
                            const valor = item.receitaRecebida ?? 0;
                            const alturaBarra = (valor / maximo) * areaAltura;

                            const x = margem +
                                index * espaco +
                                (espaco - larguraBarra) / 2;

                            const y = margem + areaAltura - alturaBarra;

                            const rotulo =
                                `${String(item.mes).padStart(2, "0")}/${String(item.ano).slice(-2)}`;

                            return (
                                <g key={`${item.ano}-${item.mes}`}>
                                    <rect
                                        x={x}
                                        y={y}
                                        width={larguraBarra}
                                        height={alturaBarra}
                                        rx="3"
                                        className="dashboard-barra-receita"
                                    >
                                        <title>
                                            {`${rotulo}/${item.ano}: ${formatarMoeda(valor)}`}
                                        </title>
                                    </rect>

                                    <text
                                        x={x + larguraBarra / 2}
                                        y={altura - 12}
                                        textAnchor="middle"
                                        className="dashboard-eixo-label"
                                    >
                                        {rotulo}
                                    </text>
                                </g>
                            );
                        })}
                    </svg>
                </div>
            </div>
        );
    };


    return (
        <div className="dashboard-page">

            <header className="dashboard-header">
                <div>
                    <h1>Dashboard</h1>
                    <p>
                        Visão geral e acompanhamento da plataforma BarberManager.
                    </p>
                </div>


                <div className="dashboard-header-acoes">
                    <div className="dashboard-atualizacao">
                        <span className="material-symbols-rounded">
                            schedule
                        </span>

                        <div>
                            <small>Última atualização</small>
                            <strong>
                                {formatarDataHora(resumo?.dataReferencia)}
                            </strong>
                        </div>
                    </div>


                    <button
                        type="button"
                        className="dashboard-btn-atualizar"
                        onClick={() => {
                            dispatch(ObterResumoDashboard());
                            dispatch(ObterHistoricoDashboard(periodoHistorico));
                        }}
                        disabled={loading || loadingHistorico}
                        title="Atualizar indicadores e histórico"
                    >
                        <span className="material-symbols-rounded">
                            refresh
                        </span>

                        {loading || loadingHistorico
                            ? "Atualizando..."
                            : "Atualizar"}
                    </button>

                </div>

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

                {error && (
                    <div className="dashboard-erro">
                        <p>{error}</p>
                        <button
                            type="button"
                            onClick={() => dispatch(ObterResumoDashboard())}
                        >
                            Tentar novamente
                        </button>
                    </div>
                )}

                <div className="dashboard-indicadores">
                    {indicadores.map((indicador) => (
                        <article
                            className="dashboard-indicador"
                            key={indicador.titulo}
                        >
                            <div className="dashboard-indicador-topo">
                                <span>{indicador.titulo}</span>
                                <span className="material-symbols-rounded">
                                    {indicador.icone}
                                </span>
                            </div>

                            <strong className={indicador.classeValor ?? ""}>
                                {loading && !resumo
                                    ? "..."
                                    : indicador.valor ?? "—"}
                            </strong>
                            {!loading && indicador.detalhe && (
                                <span className="dashboard-indicador-detalhe">
                                    {indicador.detalhe}
                                </span>
                            )}

                            <small>
                                {loading && !resumo
                                    ? "Carregando indicadores..."
                                    : indicador.descricao}
                            </small>
                        </article>
                    ))}
                </div>
            </section>
            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div>
                        <h2>Alertas financeiros</h2>
                        <p>
                            Cobranças que precisam de acompanhamento.
                        </p>
                    </div>
                </div>

                <div className="dashboard-alertas">
                    <button
                        type="button"
                        className="dashboard-alerta dashboard-alerta-vencidas"
                        onClick={() => navigate("/faturas?status=Vencida")}
                    >
                        <div className="dashboard-alerta-icone">
                            <span className="material-symbols-rounded">
                                event_busy
                            </span>
                        </div>

                        <div className="dashboard-alerta-conteudo">
                            <span>Faturas vencidas</span>

                            <strong>
                                {loading && !resumo
                                    ? "..."
                                    : resumo?.faturasVencidas ?? 0}
                            </strong>

                            <small>
                                Consultar cobranças vencidas
                            </small>
                        </div>

                        <span className="material-symbols-rounded dashboard-alerta-seta">
                            arrow_forward
                        </span>
                    </button>

                    <button
                        type="button"
                        className="dashboard-alerta dashboard-alerta-falhas"
                        onClick={() => navigate("/faturas?status=FalhaPagamento")}
                    >
                        <div className="dashboard-alerta-icone">
                            <span className="material-symbols-rounded">
                                error
                            </span>
                        </div>

                        <div className="dashboard-alerta-conteudo">
                            <span>Falhas de pagamento</span>

                            <strong>
                                {loading && !resumo
                                    ? "..."
                                    : resumo?.faturasComFalha ?? 0}
                            </strong>

                            <small>
                                Consultar cobranças com falha
                            </small>
                        </div>

                        <span className="material-symbols-rounded dashboard-alerta-seta">
                            arrow_forward
                        </span>
                    </button>
                </div>
            </section>


            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div>
                        <h2>Alertas operacionais</h2>
                        <p>
                            Acompanhe situações que exigem atenção administrativa.
                        </p>
                    </div>
                </div>

                <div className="dashboard-alertas">
                    <button
                        type="button"
                        className="dashboard-alerta dashboard-alerta-inadimplentes"
                        onClick={() =>
                            navigate("/assinaturas?status=Inadimplente")
                        }
                    >
                        <span className="dashboard-alerta-icone">
                            <span className="material-symbols-rounded">
                                warning
                            </span>
                        </span>

                        <span className="dashboard-alerta-conteudo">
                            <span>Assinaturas inadimplentes</span>

                            <strong>
                                {loading && !resumo
                                    ? "..."
                                    : resumo?.assinaturasInadimplentes ?? 0}
                            </strong>

                            <small>
                                Consultar assinaturas inadimplentes
                            </small>
                        </span>

                        <span className="material-symbols-rounded dashboard-alerta-seta">
                            arrow_forward
                        </span>
                    </button>

                    <button
                        type="button"
                        className="dashboard-alerta dashboard-alerta-suspensas"
                        onClick={() =>
                            navigate("/barbearias?status=Suspenso")
                        }
                    >
                        <span className="dashboard-alerta-icone">
                            <span className="material-symbols-rounded">
                                store
                            </span>
                        </span>

                        <span className="dashboard-alerta-conteudo">
                            <span>Barbearias suspensas</span>

                            <strong>
                                {loading && !resumo
                                    ? "..."
                                    : resumo?.empresasSuspensas ?? 0}
                            </strong>

                            <small>
                                Consultar barbearias com acesso suspenso
                            </small>
                        </span>

                        <span className="material-symbols-rounded dashboard-alerta-seta">
                            arrow_forward
                        </span>
                    </button>
                </div>
            </section>

            <button
                type="button"
                className="dashboard-alerta dashboard-alerta-suspensas"
                onClick={() =>
                    navigate("/barbearias?status=Suspenso")
                }
            >
                <span className="dashboard-alerta-icone">
                    <span className="material-symbols-rounded">
                        store
                    </span>
                </span>

                <span className="dashboard-alerta-conteudo">
                    <span>Barbearias suspensas</span>

                    <strong>
                        {loading && !resumo
                            ? "..."
                            : resumo?.empresasSuspensas ?? 0}
                    </strong>

                    <small>
                        Consultar barbearias com acesso suspenso
                    </small>
                </span>

                <span className="material-symbols-rounded dashboard-alerta-seta">
                    arrow_forward
                </span>
            </button>


            <section className="dashboard-section">
                <div className="dashboard-section-header">
                    <div className="dashboard-periodo">
                        <label htmlFor="periodoHistorico">
                            Período:
                        </label>

                        <select
                            id="periodoHistorico"
                            value={periodoHistorico}
                            onChange={(e) => setPeriodoHistorico(
                                Number(e.target.value)
                            )}
                        >
                            <option value={6}>Últimos 6 meses</option>
                            <option value={12}>Últimos 12 meses</option>
                            <option value={24}>Últimos 24 meses</option>
                        </select>
                    </div>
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

                        {loadingHistorico ? (
                            <div className="dashboard-placeholder">
                                <p>Carregando histórico de assinaturas...</p>
                            </div>
                        ) : errorHistorico ? (
                            <div className="dashboard-placeholder">
                                <p>{errorHistorico}</p>
                                <button
                                    type="button"
                                    onClick={() => dispatch(
                                        ObterHistoricoDashboard(periodoHistorico)
                                    )}
                                >
                                    Tentar novamente
                                </button>
                            </div>
                        ) : (
                            <GraficoAssinaturas
                                meses={historico?.meses ?? []}
                            />
                        )}
                    </article>

                    <article className="dashboard-analise-card">
                        <h3>Evolução financeira</h3>

                        {loadingHistorico ? (
                            <div className="dashboard-placeholder">
                                <p>Carregando histórico financeiro...</p>
                            </div>
                        ) : errorHistorico ? (
                            <div className="dashboard-placeholder">
                                <p>{errorHistorico}</p>
                                <button
                                    type="button"
                                    onClick={() => dispatch(
                                        ObterHistoricoDashboard(periodoHistorico)
                                    )}
                                >
                                    Tentar novamente
                                </button>
                            </div>
                        ) : (
                            <GraficoReceita
                                meses={historico?.meses ?? []}
                            />
                        )}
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
