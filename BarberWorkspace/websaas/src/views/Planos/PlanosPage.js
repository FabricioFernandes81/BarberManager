
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    ListarPlanos,
    AtualizarFiltroPlanos,
    LimparErroPlanos
} from "../../action/action.Planos";

import "../../assets/css/PlanosPage.css";

function formatarMoeda(valor) {
    if (valor === null || valor === undefined) {
        return "-";
    }

    return Number(valor).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
}

function classeStatus(status) {
    const valor = String(status || "").toLowerCase();

    if (valor.includes("ativ") && !valor.includes("inativ")) {
        return "planos-status-ativo";
    }

    if (valor.includes("susp")) {
        return "planos-status-suspenso";
    }

    if (valor.includes("inativ")) {
        return "planos-status-inativo";
    }

    return "planos-status-default";
}

export function PlanosPage() {
    const dispatch = useDispatch();

    const {
        planos,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector(state => state.Planos);

    useEffect(() => {
        dispatch(ListarPlanos());
    }, [dispatch]);

    function pesquisar(event) {
        event.preventDefault();

        dispatch(ListarPlanos({
            pageNumber: 1
        }));
    }

    function alterarFiltro(field, value) {
        dispatch(AtualizarFiltroPlanos(field, value));
    }

    function alterarPagina(pageNumber) {
        if (
            loading ||
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages
        ) {
            return;
        }

        dispatch(ListarPlanos({ pageNumber }));
    }

    function tentarNovamente() {
        dispatch(LimparErroPlanos());
        dispatch(ListarPlanos());
    }

    return (
        <section className="planos-page">

            <header className="planos-header">
                <div>
                    <h1>Planos</h1>
                    <p>
                        Consulte os planos disponíveis na plataforma.
                    </p>
                </div>

                <div className="planos-total">
                    <strong>{paginacao.totalRecords}</strong>
                    <span>Planos cadastrados</span>
                </div>
            </header>

            <form
                className="planos-filtros"
                onSubmit={pesquisar}
            >
                <input
                    type="search"
                    value={filtros.searchTerm}
                    onChange={event =>
                        alterarFiltro(
                            "searchTerm",
                            event.target.value
                        )
                    }
                    placeholder="Pesquisar plano..."
                />

                <select
                    value={filtros.status}
                    onChange={event =>
                        alterarFiltro(
                            "status",
                            event.target.value
                        )
                    }
                >
                    <option value="">Todos os status</option>
                    <option value="Ativo">Ativo</option>
                    <option value="Suspenso">Suspenso</option>
                    <option value="Inativo">Inativo</option>
                </select>

                <button type="submit" disabled={loading}>
                    Pesquisar
                </button>
            </form>

            {error && (
                <div className="planos-error">
                    <span>{error}</span>

                    <button
                        type="button"
                        onClick={tentarNovamente}
                        disabled={loading}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            <div className="planos-table-container">
                <table className="planos-table">
                    <thead>
                        <tr>
                            <th>Nome do plano</th>
                            <th>Valor mensal</th>
                            <th>Valor anual</th>
                            <th>Limite profissionais</th>
                            <th>Limite empresas</th>
                            <th>Status</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="6" className="planos-table-message">
                                    Carregando planos...
                                </td>
                            </tr>
                        ) : error ? (
                            <tr>
                                <td colSpan="6" className="planos-table-message">
                                    Não foi possível carregar os planos.
                                </td>
                            </tr>
                        ) : planos.length === 0 ? (
                            <tr>
                                <td colSpan="6" className="planos-table-message">
                                    Nenhum plano encontrado.
                                </td>
                            </tr>
                        ) : (
                            planos.map(plano => (
                                <tr key={plano.id}>
                                    <td>
                                        <strong>{plano.nome}</strong>
                                    </td>

                                    <td>
                                        {formatarMoeda(plano.valorMensal)}
                                    </td>

                                    <td>
                                        {formatarMoeda(plano.valorAnual)}
                                    </td>

                                    <td>
                                        {plano.limiteProfissionais}
                                    </td>

                                    <td>
                                        {plano.limiteEmpresa}
                                    </td>

                                    <td>
                                        <span
                                            className={`planos-status ${classeStatus(plano.ativo)}`}
                                        >
                                            {plano.ativo || "-"}
                                        </span>
                                    </td>
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>

            <footer className="planos-pagination">
                <span>
                    Página {paginacao.pageNumber} de{" "}
                    {paginacao.totalPages || 1}
                    {" "} — {paginacao.totalRecords} registros
                </span>

                <div>
                    <button
                        type="button"
                        disabled={
                            loading ||
                            paginacao.pageNumber <= 1
                        }
                        onClick={() =>
                            alterarPagina(paginacao.pageNumber - 1)
                        }
                    >
                        Anterior
                    </button>

                    <button
                        type="button"
                        disabled={
                            loading ||
                            paginacao.pageNumber >= paginacao.totalPages
                        }
                        onClick={() =>
                            alterarPagina(paginacao.pageNumber + 1)
                        }
                    >
                        Próxima
                    </button>
                </div>
            </footer>

        </section>
    );
}
