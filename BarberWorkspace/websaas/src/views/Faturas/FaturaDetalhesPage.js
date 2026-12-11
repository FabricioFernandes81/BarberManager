
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useParams } from "react-router-dom";

import {
    ObterDetalhesFatura,
    ObterStatusPagamentoFatura,
    ListarTentativasPagamentoFatura,
    LimparDetalhesFatura,
    LimparPagamento
} from "../../action/action.Faturas";

import "../../assets/css/FaturaDetalhesPage.css";

const formatarMoeda = (valor) => {
    return Number(valor ?? 0).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
};

const formatarData = (data) => {
    if (!data) return "—";

    return new Date(data).toLocaleDateString("pt-BR");
};

const formatarDataHora = (data) => {
    if (!data) return "—";

    return new Date(data).toLocaleString("pt-BR");
};

const formatarStatus = (status) => {
    const nomes = {
        Pendente: "Pendente",
        Paga: "Paga",
        Vencida: "Vencida",
        Cancelada: "Cancelada",
        EmProcessamento: "Em processamento",
        FalhaPagamento: "Falha no pagamento"
    };

    return nomes[status] || status || "Não informado";
};

const obterClasseStatus = (status) => {
    const classes = {
        Pendente: "pendente",
        Paga: "paga",
        Vencida: "falha",
        Cancelada: "cancelada",
        EmProcessamento: "processando",
        FalhaPagamento: "falha"
    };

    return classes[status] || "default";
};

const formatarMetodoPagamento = (metodo) => {
    const metodos = {
        1: "Pix",
        2: "Cartão de crédito",
        Pix: "Pix",
        CartaoCredito: "Cartão de crédito"
    };

    return metodos[metodo] || metodo || "Não informado";
};

export const FaturaDetalhesPage = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    const { faturaId } = useParams();

    const {
        detalhes,
        statusPagamento,
        tentativasPagamento,
        loadingDetalhes,
        loadingStatusPagamento,
        loadingTentativasPagamento,
        errorDetalhes,
        errorPagamento
    } = useSelector((state) => state.Faturas);

    useEffect(() => {
        dispatch(ObterDetalhesFatura(faturaId));
        dispatch(ObterStatusPagamentoFatura(faturaId));
        dispatch(ListarTentativasPagamentoFatura(faturaId));

        return () => {
            dispatch(LimparDetalhesFatura());
            dispatch(LimparPagamento());
        };
    }, [dispatch, faturaId]);

    const tentarNovamente = () => {
        dispatch(ObterDetalhesFatura(faturaId));
        dispatch(ObterStatusPagamentoFatura(faturaId));
        dispatch(ListarTentativasPagamentoFatura(faturaId));
    };

    const dadosStatus = statusPagamento || detalhes;
const transacoes = detalhes?.transacoes ?? [];
    return (
        <div className="fatura-detalhes-page">

            <div className="fatura-detalhes-header">
                <div>
                    <h1>Detalhes da fatura</h1>
                    <p>
                        Informações financeiras e histórico de pagamentos.
                    </p>
                </div>

                <button
                    type="button"
                    className="fatura-detalhes-btn-voltar"
                    onClick={() => navigate(-1)}
                >
                    Voltar
                </button>
            </div>

            {(errorDetalhes || errorPagamento) && (
                <div className="fatura-detalhes-erro">
                    <span>
                        {errorDetalhes || errorPagamento}
                    </span>

                    <button
                        type="button"
                        onClick={tentarNovamente}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            {loadingDetalhes ? (
                <div className="fatura-detalhes-loading">
                    Carregando detalhes da fatura...
                </div>
            ) : errorDetalhes ? (
                <div className="fatura-detalhes-vazio">
                    Não foi possível carregar os detalhes da fatura.
                </div>
            ) : !detalhes ? (
                <div className="fatura-detalhes-vazio">
                    Nenhum detalhe encontrado.
                </div>
            ) : (
                <>
                    <section className="fatura-resumo">
                        <div className="fatura-resumo-item">
                            <span>Valor da fatura</span>
                            <strong>
                                {formatarMoeda(detalhes.valor)}
                            </strong>
                        </div>

                        <div className="fatura-resumo-item">
                            <span>Status</span>

                            <strong>
                                {loadingStatusPagamento
                                    ? "Consultando..."
                                    : formatarStatus(
                                        dadosStatus?.status
                                    )}
                            </strong>
                        </div>

                        <div className="fatura-resumo-item">
                            <span>Vencimento</span>
                            <strong>
                                {formatarData(
                                    detalhes.vencimento
                                )}
                            </strong>
                        </div>

                        <div className="fatura-resumo-item">
                            <span>Data do pagamento</span>
                            <strong>
                                {formatarData(
                                    dadosStatus?.dataPagamento
                                    || detalhes.dataPagamento
                                )}
                            </strong>
                        </div>
                    </section>

                    <section className="fatura-info-card">
                        <h2>Informações do pagamento</h2>

                        {loadingStatusPagamento ? (
                            <p>Consultando informações...</p>
                        ) : (
                            <div className="fatura-info-grid">
                                <div>
                                    <span>Método de pagamento</span>
                                    <strong>
                                        {formatarMetodoPagamento(
                                            dadosStatus?.metodoPagamento
                                        )}
                                    </strong>
                                </div>

                                <div>
                                    <span>Provedor</span>
                                    <strong>
                                        {dadosStatus?.provedor
                                            || detalhes.transacoes?.[0]?.provedor
                                            || "—"}
                                    </strong>
                                </div>

                                <div>
                                    <span>Referência gateway</span>
                                    <strong>
                                        {dadosStatus?.referenciaGateway
                                            || detalhes.transacoes?.[0]?.referenciaGateway
                                            || "—"}
                                    </strong>
                                </div>

                                <div>
                                    <span>Transação</span>
                                    <strong>
                                        {dadosStatus?.transacaoId || "—"}
                                    </strong>
                                </div>

                                <div>
                                    <span>Status da transação</span>
                                    <strong>
                                        {formatarStatus(
                                            dadosStatus?.statusTransacao
                                        )}
                                    </strong>
                                </div>

                                <div>
                                    <span>Data do processamento</span>
                                    <strong>
                                        {formatarDataHora(
                                            dadosStatus?.dataProcessamento
                                        )}
                                    </strong>
                                </div>
                            </div>
                        )}
                    </section>

                    <section className="fatura-periodo-card">
                        <h2>Período da cobrança</h2>

                        <div className="fatura-info-grid">
                            <div>
                                <span>Início</span>
                                <strong>
                                    {formatarData(
                                        detalhes.periodoInicio
                                    )}
                                </strong>
                            </div>

                            <div>
                                <span>Fim</span>
                                <strong>
                                    {formatarData(
                                        detalhes.periodoFim
                                    )}
                                </strong>
                            </div>
                        </div>
                    </section>

                    <section className="fatura-transacoes-card">
    <div className="fatura-transacoes-header">
        <div>
            <h2>Transações da fatura</h2>
            <p>
                Histórico das operações realizadas no gateway de pagamento.
            </p>
        </div>

        <span>
            {transacoes.length} transação(ões)
        </span>
    </div>

    {transacoes.length === 0 ? (
        <div className="fatura-detalhes-vazio">
            Nenhuma transação registrada para esta fatura.
        </div>
    ) : (
        <div className="fatura-tabela-container">
            <table className="fatura-transacoes-tabela">
              <thead>
    <tr>
        <th>Provedor</th>
        <th>Método</th>
        <th>Referência gateway</th>
        <th>Referência Asaas</th>
        <th>Valor</th>
        <th>Status</th>
        <th>Cadastro</th>
        <th>Processamento</th>
        <th>Código do erro</th>
        <th>Mensagem do erro</th>
    </tr>
</thead>

    <tbody>
    {tentativasPagamento.map((item) => (
        <tr key={item.id}>
            <td>{item.provedor || "—"}</td>

            <td>
                {formatarMetodoPagamento(item.metodoPagamento)}
            </td>

            <td>
                {item.referenciaGateway || "—"}
            </td>

            <td>
                {item.referenciaClienteAsaas || "—"}
            </td>

            <td>{formatarMoeda(item.valor)}</td>

            <td>
                <span
                    className={`fatura-status ${obterClasseStatus(item.status)}`}
                >
                    {formatarStatus(item.status)}
                </span>
            </td>

            <td>
                {formatarDataHora(item.dataCadastro)}
            </td>

            <td>
                {formatarDataHora(item.dataProcessamento)}
            </td>

            <td>
                {item.codigoErro ? (
                    <code className="fatura-codigo-erro">
                        {item.codigoErro}
                    </code>
                ) : "—"}
            </td>

            <td>
                <span className="fatura-mensagem-erro">
                    {item.mensagemErro || "—"}
                </span>
            </td>
        </tr>
    ))}
</tbody>
            </table>
        </div>
    )}
</section>
                </>
            )}
        </div>
    );
};
