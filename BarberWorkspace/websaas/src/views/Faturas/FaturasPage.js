
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useParams } from "react-router-dom";

import {
    ListarFaturasPorAssinatura,
    LimparErroFaturas
} from "../../action/action.Faturas";

import "../../assets/css/FaturasPage.css";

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

const obterClasseStatus = (status) => {
    const classes = {
        Pendente: "pendente",
        Paga: "paga",
        Vencida: "vencida",
        Cancelada: "cancelada",
        EmProcessamento: "processando",
        FalhaPagamento: "falha"
    };

    return classes[status] || "default";
};

const formatarStatus = (status) => {
    const nomes = {
        EmProcessamento: "Em processamento",
        FalhaPagamento: "Falha no pagamento"
    };

    return nomes[status] || status;
};

export const FaturasPage = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    const { assinaturaId } = useParams();

    const {
        faturas,
        loading,
        error,
        paginacao
    } = useSelector((state) => state.Faturas);

    useEffect(() => {
        dispatch(
            ListarFaturasPorAssinatura(assinaturaId, {
                pageNumber: 1
            })
        );
    }, [dispatch, assinaturaId]);

    const alterarPagina = (pagina) => {
        if (
            pagina < 1 ||
            pagina > paginacao.totalPages ||
            pagina === paginacao.pageNumber
        ) {
            return;
        }

        dispatch(
            ListarFaturasPorAssinatura(assinaturaId, {
                pageNumber: pagina
            })
        );
    };

    const tentarNovamente = () => {
        dispatch(LimparErroFaturas());

        dispatch(
            ListarFaturasPorAssinatura(assinaturaId)
        );
    };

    const alterarQuantidadePorPagina = (quantidade) => {
    dispatch(
        ListarFaturasPorAssinatura(assinaturaId, {
            pageNumber: 1,
            pageSize: Number(quantidade)
        })
    );
};

    return (
        <div className="faturas-page">

            <div className="faturas-header">
    <div>
        <h1>Faturas da assinatura</h1>
        <p>
            Histórico de cobranças da assinatura selecionada.
        </p>
        <span className="faturas-total-registros">
            {paginacao.totalRecords} fatura(s) encontrada(s)
        </span>
    </div>

    <button
        type="button"
        className="faturas-btn-voltar"
        onClick={() => navigate("/assinaturas")}
    >
        Voltar para assinaturas
    </button>
</div>

            {error && (
                <div className="faturas-erro">
                    <span>{error}</span>

                    <button
                        type="button"
                        onClick={tentarNovamente}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            <div className="faturas-tabela-container">

            <div className="faturas-controles">
    <div className="faturas-campo">
        <label htmlFor="quantidadeFaturas">
            Faturas por página
        </label>

        <select
            id="quantidadeFaturas"
            value={paginacao.pageSize}
            onChange={(e) =>
                alterarQuantidadePorPagina(e.target.value)
            }
            disabled={loading}
        >
            <option value={10}>10</option>
            <option value={25}>25</option>
            <option value={50}>50</option>
        </select>
    </div>
</div>
                <table className="faturas-tabela">
                    <thead>
                        <tr>
                            <th>Período inicial</th>
                            <th>Período final</th>
                            <th>Valor</th>
                            <th>Vencimento</th>
                            <th>Data pagamento</th>
                            <th>Status</th>
                            <th>Ações</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Carregando faturas...
                                </td>
                            </tr>
                        ) : error ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Não foi possível carregar as faturas.
                                </td>
                            </tr>
                        ) : faturas.length === 0 ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Nenhuma fatura encontrada para esta assinatura.
                                </td>
                            </tr>
                        ) : (
                            faturas.map((fatura) => (
                                <tr key={fatura.id}>
                                    <td>
                                        {formatarData(fatura.periodoInicio)}
                                    </td>

                                    <td>
                                        {formatarData(fatura.periodoFim)}
                                    </td>

                                    <td>
                                        {formatarMoeda(fatura.valor)}
                                    </td>

                                    <td>
                                        {formatarData(fatura.vencimento)}
                                    </td>

                                    <td>
                                        {formatarData(fatura.dataPagamento)}
                                    </td>

                                    <td>
                                        <span
                                            className={`faturas-status ${obterClasseStatus(
                                                fatura.status
                                            )}`}
                                        >
                                            {formatarStatus(fatura.status)}
                                        </span>
                                    </td>
                                    <td>
                                    <button
                                        type="button"
                                        className="faturas-btn-voltar"
                                        onClick={() =>
                                            navigate(`/faturas/${fatura.id}`)
                                        }
                                    >
                                        Detalhes
                                    </button>
                                </td>
                                </tr>
                                
                            ))
                        )}
                    </tbody>
                </table>
            </div>

            <div className="faturas-paginacao">
                <span>
                  Página {paginacao.pageNumber} de {Math.max(paginacao.totalPages, 1)}
                    {" · "}
                    {paginacao.totalRecords} registros
                </span>

                <div>
                    <button
                        type="button"
                        onClick={() =>
                            alterarPagina(paginacao.pageNumber - 1)
                        }
                        disabled={loading || paginacao.pageNumber <= 1}
                    >
                        Anterior
                    </button>

                    <button
                        type="button"
                        onClick={() =>
                            alterarPagina(paginacao.pageNumber + 1)
                        }
                        disabled={
                            loading ||
                            paginacao.pageNumber >= paginacao.totalPages
                        }
                    >
                        Próxima
                    </button>
                </div>
            </div>

        </div>
    );
};
