
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useSearchParams } from "react-router-dom";


import {
    ListarAssinaturas,
    AtualizarFiltroAssinaturas,
    LimparErroAssinaturas
} from "../../action/action.Assinaturas";

import "../../assets/css/AssinaturasPage.css";

const statusOptions = [
    { value: "", label: "Todos os status" },
    { value: "Pendente", label: "Pendente" },
    { value: "Ativa", label: "Ativa" },
    { value: "Suspensa", label: "Suspensa" },
    { value: "Cancelada", label: "Cancelada" },
    { value: "Expirada", label: "Expirada" },
    { value: "Inadimplente", label: "Inadimplente" }
];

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
        Ativa: "ativa",
        Pendente: "pendente",
        Suspensa: "suspensa",
        Cancelada: "cancelada",
        Expirada: "expirada",
        Inadimplente: "inadimplente"
    };

    return classes[status] || "default";
};

export const AssinaturasPage = () => {
    const dispatch = useDispatch();

    const [searchParams, setSearchParams] = useSearchParams();

const statusUrl = searchParams.get("status") || "";

const statusPermitidos = [
    "Pendente",
    "Ativa",
    "Suspensa",
    "Cancelada",
    "Expirada",
    "Inadimplente"
];

const statusInicial = statusPermitidos.includes(statusUrl)
    ? statusUrl
    : "";

    const {
        assinaturas,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector((state) => state.Assinaturas);


   useEffect(() => {
    dispatch(
        AtualizarFiltroAssinaturas("status", statusInicial)
    );

    dispatch(ListarAssinaturas({
        pageNumber: 1,
        status: statusInicial
    }));
}, [dispatch, statusInicial]);

    const atualizarFiltro = (campo, valor) => {
        dispatch(AtualizarFiltroAssinaturas(campo, valor));
    };

    const pesquisar = () => {
        dispatch(ListarAssinaturas({ pageNumber: 1 }));
    };

   const limparFiltros = () => {
    dispatch(AtualizarFiltroAssinaturas("searchTerm", ""));
    dispatch(AtualizarFiltroAssinaturas("status", ""));

    setSearchParams({});

    dispatch(ListarAssinaturas({
        pageNumber: 1,
        searchTerm: "",
        status: ""
    }));
};

const alterarQuantidadePorPagina = (quantidade) => {
    dispatch(ListarAssinaturas({
        pageNumber: 1,
        pageSize: Number(quantidade)
    }));
};
    const navigate = useNavigate();

    const alterarPagina = (pagina) => {
        if (
            pagina < 1 ||
            pagina > paginacao.totalPages ||
            pagina === paginacao.pageNumber
        ) {
            return;
        }

        dispatch(ListarAssinaturas({ pageNumber: pagina }));
    };

    const tentarNovamente = () => {
        dispatch(LimparErroAssinaturas());
        dispatch(ListarAssinaturas());
    };

    return (
        <div className="assinaturas-page">
            <div className="assinaturas-header">
                <div>
                    <h1>Assinaturas</h1>
                    <p>
                        Consulte e acompanhe as assinaturas das barbearias.
                    </p>
                </div>

                <div className="assinaturas-total">
                    <span>Total de registros</span>
                    <strong>{paginacao.totalRecords}</strong>
                </div>
            </div>

            <div className="assinaturas-filtros">
                <div className="assinaturas-campo">
                    <label htmlFor="pesquisaEmpresa">
                        Empresa
                    </label>

                    <input
                        id="pesquisaEmpresa"
                        type="text"
                        placeholder="Pesquisar empresa..."
                        value={filtros.searchTerm}
                        onChange={(e) =>
                            atualizarFiltro("searchTerm", e.target.value)
                        }
                        onKeyDown={(e) => {
                            if (e.key === "Enter") pesquisar();
                        }}
                    />
                </div>

                <div className="assinaturas-campo">
                    <label htmlFor="filtroStatus">
                        Status
                    </label>

                    <select
                        id="filtroStatus"
                        value={filtros.status}
                        onChange={(e) =>
                            atualizarFiltro("status", e.target.value)
                        }
                    >
                        {statusOptions.map((item) => (
                            <option
                                key={item.value}
                                value={item.value}
                            >
                                {item.label}
                            </option>
                        ))}
                    </select>
                </div>
                            <div className="assinaturas-campo assinaturas-campo-paginacao">
    <label htmlFor="quantidadeRegistros">
        Registros por página
    </label>

    <select
        id="quantidadeRegistros"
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
                <button
                    type="button"
                    className="assinaturas-btn-pesquisar"
                    onClick={pesquisar}
                    disabled={loading}
                >
                    Pesquisar
                </button>

                <button
    type="button"
    className="assinaturas-btn-limpar"
    onClick={limparFiltros}
    disabled={loading}
>
    Limpar filtros
</button>
            </div>
                        
            {error && (
                <div className="assinaturas-erro">
                    <span>{error}</span>

                    <button
                        type="button"
                        onClick={tentarNovamente}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            <div className="assinaturas-tabela-container">
                <table className="assinaturas-tabela">
                    <thead>
                        <tr>
                            <th>Empresa</th>
                            <th>Plano</th>
                            <th>Valor</th>
                            <th>Início</th>
                            <th>Vencimento</th>
                            <th>Último pagamento</th>
                            <th>Dias para vencer</th>
                            <th>Status</th>
                            <th>Renovação</th>
                            <th>Trial</th>
                            <th>Ações</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="10" className="assinaturas-vazio">
                                    Carregando assinaturas...
                                </td>
                            </tr>
                        ) : error ? (
                            <tr>
                                <td colSpan="11" className="assinaturas-vazio">
                                    Não foi possível carregar os registros.
                                </td>
                            </tr>
                        ) : assinaturas.length === 0 ? (
                            <tr>
                                <td colSpan="11" className="assinaturas-vazio">
                                    Nenhuma assinatura encontrada.
                                </td>
                            </tr>
                        ) : (
                            assinaturas.map((assinatura) => (
                                <tr key={assinatura.id}>
                                    <td>{assinatura.empresa}</td>
                                    <td>{assinatura.plano}</td>
                                    <td>{formatarMoeda(assinatura.valor)}</td>
                                    <td>{formatarData(assinatura.dataInicio)}</td>
                                    <td>{formatarData(assinatura.dataVencimento)}</td>
                                    <td>
                                        {formatarData(
                                            assinatura.dataUltimoPagamento
                                        )}
                                    </td>
                                    <td>
                                        {assinatura.diasParaVencer}
                                    </td>
                                    <td>
                                        <span
                                            className={`assinaturas-status ${obterClasseStatus(
                                                assinatura.status
                                            )}`}
                                        >
                                            {assinatura.status}
                                        </span>
                                    </td>
                                    <td>
                                        {assinatura.renovacaoAutomatica
                                            ? "Sim"
                                            : "Não"}
                                    </td>
                                    <td>
                                        {assinatura.trial ? "Sim" : "Não"}
                                    </td>

                                <td>
    <button
        type="button"
        className="assinaturas-btn-pesquisar"
        onClick={() =>
            navigate(`/assinaturas/${assinatura.id}/faturas`)
        }
    >
        Faturas
    </button>
</td>

                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>
            
            <div className="assinaturas-paginacao">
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
                        disabled={
                            loading || paginacao.pageNumber <= 1
                        }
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
