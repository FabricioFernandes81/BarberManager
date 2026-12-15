
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    ListarAdministradoresBarbearias,
    AtualizarFiltroAdministradoresBarbearias
} from "../../action/action.AdministradoresBarbearias";

import "../../assets/css/AdministradoresBarbeariasPage.css";

export function AdministradoresBarbeariasPage() {
    const dispatch = useDispatch();

    const {
        administradores,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector(
        state => state.AdministradoresBarbearias
    );

    useEffect(() => {
        dispatch(
            ListarAdministradoresBarbearias({
                pageNumber: 1,
                pageSize: 10
            })
        );
    }, [dispatch]);

    function pesquisar(event) {
        event.preventDefault();

        dispatch(
            ListarAdministradoresBarbearias({
                pageNumber: 1
            })
        );
    }

    function alterarPagina(pageNumber) {
        if (
            loading ||
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages
        ) {
            return;
        }

        dispatch(
            ListarAdministradoresBarbearias({
                pageNumber
            })
        );
    }

    function formatarStatus(status) {
        return String(status || "-");
    }

    function classeStatus(status) {
        const valor = String(status || "").toLowerCase();

        if (valor.includes("ativ")) return "status-active";
        if (valor.includes("susp")) return "status-suspended";
        if (valor.includes("pend")) return "status-pending";

        return "status-default";
    }

    return (
        <section className="administradores-barbearias-page">

            <header className="administradores-header">
                <div>
                    <h1>Administradores das Barbearias</h1>
                    <p>
                        Consulte os responsáveis e administradores
                        das empresas cadastradas na plataforma.
                    </p>
                </div>

                <div className="administradores-total">
                    <strong>{paginacao.totalRecords}</strong>
                    <span>Administradores encontrados</span>
                </div>
            </header>

            <form
                className="administradores-search"
                onSubmit={pesquisar}
            >
                <input
                    type="search"
                    value={filtros.searchTerm}
                    onChange={event =>
                        dispatch(
                            AtualizarFiltroAdministradoresBarbearias(
                                "searchTerm",
                                event.target.value
                            )
                        )
                    }
                    placeholder="Pesquisar por proprietário, empresa ou e-mail..."
                />

                <button type="submit" disabled={loading}>
                    Pesquisar
                </button>
            </form>

            {error && (
                <div className="administradores-error">
                    {error}
                </div>
            )}

            <div className="administradores-table-container">
                <table className="administradores-table">
                    <thead>
                        <tr>
                            <th>Proprietário</th>
                            <th>Barbearia</th>
                            <th>E-mail</th>
                            <th>E-mail confirmado</th>
                            <th>Status da empresa</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="5" className="table-message">
                                    Carregando administradores...
                                </td>
                            </tr>
                        ) : administradores.length === 0 ? (
                            <tr>
                                <td colSpan="5" className="table-message">
                                    Nenhum administrador encontrado.
                                </td>
                            </tr>
                        ) : (
                            administradores.map((item, index) => (
                                <tr
                                    key={`${item.usuarioId}-${item.empresaId}-${index}`}
                                >
                                    <td>{item.nomeProprietario || "-"}</td>

                                    <td>{item.nomeEmpresa || "-"}</td>

                                    <td>{item.email || "-"}</td>

                                    <td>
                                        <span
                                            className={`status-badge ${
                                                item.emailConfirmado
                                                    ? "status-active"
                                                    : "status-pending"
                                            }`}
                                        >
                                            {item.emailConfirmado
                                                ? "Confirmado"
                                                : "Pendente"}
                                        </span>
                                    </td>

                                    <td>
                                        <span
                                            className={`status-badge ${classeStatus(item.statusEmpresa)}`}
                                        >
                                            {formatarStatus(item.statusEmpresa)}
                                        </span>
                                    </td>
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>

            <footer className="administradores-pagination">
                <span>
                    Página {paginacao.pageNumber} de{" "}
                    {paginacao.totalPages || 1}
                </span>

                <div>
                    <button
                        type="button"
                        disabled={
                            loading || paginacao.pageNumber <= 1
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
