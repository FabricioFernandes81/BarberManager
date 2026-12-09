
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    ListarBarbearias,
    AtualizarFiltroBarbearias
} from "../../action/action.Barbearias";

import "../../assets/css/BarbeariasPage.css";

export function BarbeariasPage() {

    const dispatch = useDispatch();

    const {
        barbearias,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector(state => state.Barbearias);

    useEffect(() => {
        dispatch(ListarBarbearias());
    }, [dispatch]);

    function pesquisar(event) {
        event.preventDefault();

        dispatch(ListarBarbearias({
            pageNumber: 1
        }));
    }

    function alterarPagina(pageNumber) {
        if (
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages ||
            loading
        ) {
            return;
        }

        dispatch(ListarBarbearias({
            pageNumber
        }));
    }

    function formatarCnpj(cnpj) {
        if (!cnpj) return "-";

        const numeros = String(cnpj).replace(/\D/g, "");

        if (numeros.length !== 14) return cnpj;

        return numeros.replace(
            /^(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})$/,
            "$1.$2.$3/$4-$5"
        );
    }

    function classeStatus(status) {
        const valor = String(status || "").toLowerCase();

        if (valor.includes("ativ")) return "status-active";
        if (valor.includes("susp")) return "status-suspended";
        if (valor.includes("pend")) return "status-pending";

        return "status-default";
    }

    return (
        <section className="barbearias-page">

            <header className="barbearias-header">

                <div>
                    <h1>Barbearias</h1>

                    <p>
                        Gerencie as barbearias cadastradas na plataforma.
                    </p>
                </div>

                <div className="barbearias-total">
                    <strong>{paginacao.totalRecords}</strong>
                    <span>Barbearias cadastradas</span>
                </div>

            </header>

            <form
                className="barbearias-search"
                onSubmit={pesquisar}
            >

                <input
                    type="search"
                    value={filtros.searchTerm}
                    onChange={(event) =>
                        dispatch(
                            AtualizarFiltroBarbearias(
                                "searchTerm",
                                event.target.value
                            )
                        )
                    }
                    placeholder="Pesquisar por nome ou CNPJ..."
                />

                <button
                    type="submit"
                    disabled={loading}
                >
                    Pesquisar
                </button>

            </form>

            {error && (
                <div className="barbearias-error">
                    {error}
                </div>
            )}

            <div className="barbearias-table-container">

                <table className="barbearias-table">

                    <thead>
                        <tr>
                            <th>Nome fantasia</th>
                            <th>CNPJ</th>
                            <th>Plano</th>
                            <th>Assinatura</th>
                            <th>Status</th>
                        </tr>
                    </thead>

                    <tbody>

                        {loading ? (

                            <tr>
                                <td colSpan="5" className="table-message">
                                    Carregando barbearias...
                                </td>
                            </tr>

                        ) : barbearias.length === 0 ? (

                            <tr>
                                <td colSpan="5" className="table-message">
                                    Nenhuma barbearia encontrada.
                                </td>
                            </tr>

                        ) : (

                            barbearias.map(empresa => (

                                <tr key={empresa.id}>

                                    <td>{empresa.nameFantasia}</td>

                                    <td>{formatarCnpj(empresa.cnpj)}</td>

                                    <td>{empresa.plano || "-"}</td>

                                    <td>
                                        {empresa.statusAssinatura || "-"}
                                    </td>

                                    <td>
                                        <span
                                            className={`status-badge ${classeStatus(empresa.status)}`}
                                        >
                                            {empresa.status || "-"}
                                        </span>
                                    </td>

                                </tr>

                            ))

                        )}

                    </tbody>

                </table>

            </div>

            <footer className="barbearias-pagination">

                <span>
                    Página {paginacao.pageNumber} de{" "}
                    {paginacao.totalPages || 1}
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
