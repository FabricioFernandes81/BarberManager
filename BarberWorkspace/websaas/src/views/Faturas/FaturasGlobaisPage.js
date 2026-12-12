import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useSearchParams } from "react-router-dom";

import { ListarFaturasGlobais } from "../../action/action.Faturas";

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

export const FaturasGlobaisPage = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();

    const [searchTerm, setSearchTerm] = useState("");
    const [status, setStatus] = useState("");
const [searchParams, setSearchParams] = useSearchParams();

const statusUrl = searchParams.get("status") || "";

const statusPermitidos = [
    "Pendente",
    "Paga",
    "Vencida",
    "Cancelada",
    "EmProcessamento",
    "FalhaPagamento"
];

const statusInicial = statusPermitidos.includes(statusUrl)
    ? statusUrl
    : "";
    const {
        faturasGlobais,
        loadingGlobais,
        errorGlobais,
        faturasGlobaisPaginacao
    } = useSelector((state) => state.Faturas);

    useEffect(() => {
    setStatus(statusInicial);

    dispatch(ListarFaturasGlobais({
        pageNumber: 1,
        pageSize: 10,
        searchTerm: "",
        status: statusInicial
    }));
}, [dispatch, statusInicial]);

    const pesquisar = (e) => {
        e.preventDefault();

        dispatch(ListarFaturasGlobais({
            pageNumber: 1,
            searchTerm,
            status
        }));
    };

   const limparFiltros = () => {
    setSearchTerm("");
    setStatus("");
    setSearchParams({});

    dispatch(ListarFaturasGlobais({
        pageNumber: 1,
        searchTerm: "",
        status: ""
    }));
};

    const alterarPagina = (pagina) => {
        if (
            pagina < 1 ||
            pagina > faturasGlobaisPaginacao.totalPages ||
            pagina === faturasGlobaisPaginacao.pageNumber
        ) {
            return;
        }

        dispatch(ListarFaturasGlobais({
            pageNumber: pagina
        }));
    };

    const alterarQuantidadePorPagina = (quantidade) => {
        dispatch(ListarFaturasGlobais({
            pageNumber: 1,
            pageSize: Number(quantidade)
        }));
    };

    const tentarNovamente = () => {
        dispatch(ListarFaturasGlobais({
            pageNumber: faturasGlobaisPaginacao.pageNumber
        }));
    };

    return (
        <div className="faturas-page">

            <div className="faturas-header">
                <div>
                    <h1>Faturas da plataforma</h1>
                    <p>
                        Consulta global das cobranças de todas as barbearias.
                    </p>

                    <span className="faturas-total-registros">
                        {faturasGlobaisPaginacao.totalRecords}
                        {" "}fatura(s) encontrada(s)
                    </span>
                </div>
            </div>

            {errorGlobais && (
                <div className="faturas-erro">
                    <span>{errorGlobais}</span>

                    <button
                        type="button"
                        onClick={tentarNovamente}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            <div className="faturas-tabela-container">

                <form
                    className="faturas-filtros-globais"
                    onSubmit={pesquisar}
                >
                    <div className="faturas-campo">
                        <label htmlFor="pesquisaEmpresa">
                            Barbearia
                        </label>

                        <input
                            id="pesquisaEmpresa"
                            type="text"
                            value={searchTerm}
                            onChange={(e) => setSearchTerm(e.target.value)}
                            placeholder="Pesquisar por nome da empresa"
                        />
                    </div>

                    <div className="faturas-campo">
                        <label htmlFor="statusFatura">
                            Status
                        </label>

                        <select
                            id="statusFatura"
                            value={status}
                            onChange={(e) => setStatus(e.target.value)}
                        >
                            <option value="">Todos os status</option>
                            <option value="Pendente">Pendente</option>
                            <option value="Paga">Paga</option>
                            <option value="Vencida">Vencida</option>
                            <option value="Cancelada">Cancelada</option>
                            <option value="EmProcessamento">
                                Em processamento
                            </option>
                            <option value="FalhaPagamento">
                                Falha no pagamento
                            </option>
                        </select>
                    </div>

                    <div className="faturas-filtros-acoes">
                        <button
                            type="submit"
                            disabled={loadingGlobais}
                        >
                            Pesquisar
                        </button>

                        <button
                            type="button"
                            onClick={limparFiltros}
                            disabled={loadingGlobais}
                        >
                            Limpar
                        </button>
                    </div>
                </form>

                <div className="faturas-controles">
                    <div className="faturas-campo">
                        <label htmlFor="quantidadeFaturasGlobais">
                            Faturas por página
                        </label>

                        <select
                            id="quantidadeFaturasGlobais"
                            value={faturasGlobaisPaginacao.pageSize}
                            onChange={(e) =>
                                alterarQuantidadePorPagina(e.target.value)
                            }
                            disabled={loadingGlobais}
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
                            <th>Barbearia</th>
                            <th>Valor</th>
                            <th>Vencimento</th>
                            <th>Data pagamento</th>
                            <th>Período</th>
                            <th>Status</th>
                            <th>Ações</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loadingGlobais ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Carregando faturas...
                                </td>
                            </tr>
                        ) : errorGlobais ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Não foi possível carregar as faturas.
                                </td>
                            </tr>
                        ) : faturasGlobais.length === 0 ? (
                            <tr>
                                <td colSpan="7" className="faturas-vazio">
                                    Nenhuma fatura encontrada.
                                </td>
                            </tr>
                        ) : (
                            faturasGlobais.map((fatura) => (
                                <tr key={fatura.id}>
                                    <td>{fatura.empresa}</td>

                                    <td>{formatarMoeda(fatura.valor)}</td>

                                    <td>{formatarData(fatura.vencimento)}</td>

                                    <td>{formatarData(fatura.dataPagamento)}</td>

                                    <td>
                                        {formatarData(fatura.periodoInicio)}
                                        {" até "}
                                        {formatarData(fatura.periodoFim)}
                                    </td>

                                    <td>
                                        <span
                                            className={`faturas-status ${
                                                obterClasseStatus(fatura.status)
                                            }`}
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
                    Página {faturasGlobaisPaginacao.pageNumber}
                    {" "}de{" "}
                    {Math.max(faturasGlobaisPaginacao.totalPages, 1)}
                    {" · "}
                    {faturasGlobaisPaginacao.totalRecords} registros
                </span>

                <div>
                    <button
                        type="button"
                        onClick={() =>
                            alterarPagina(
                                faturasGlobaisPaginacao.pageNumber - 1
                            )
                        }
                        disabled={
                            loadingGlobais ||
                            faturasGlobaisPaginacao.pageNumber <= 1
                        }
                    >
                        Anterior
                    </button>

                    <button
                        type="button"
                        onClick={() =>
                            alterarPagina(
                                faturasGlobaisPaginacao.pageNumber + 1
                            )
                        }
                        disabled={
                            loadingGlobais ||
                            faturasGlobaisPaginacao.pageNumber >=
                                faturasGlobaisPaginacao.totalPages
                        }
                    >
                        Próxima
                    </button>
                </div>
            </div>

        </div>
    );
};