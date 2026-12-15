
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    ListarUsuariosSaas,
    AtualizarFiltroUsuariosSaas
} from "../../action/action.UsuariosSaas";

import "../../assets/css/UsuariosSaasPage.css";

export function UsuariosSaasPage() {
    const dispatch = useDispatch();

    const {
        usuarios,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector(state => state.UsuariosSaas);

    useEffect(() => {
        dispatch(ListarUsuariosSaas({
            pageNumber: 1,
            pageSize: 10
        }));
    }, [dispatch]);

    function pesquisar(event) {
        event.preventDefault();

        dispatch(ListarUsuariosSaas({
            pageNumber: 1
        }));
    }

    function alterarPagina(pageNumber) {
        if (
            loading ||
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages
        ) {
            return;
        }

        dispatch(ListarUsuariosSaas({ pageNumber }));
    }

    function alterarQuantidadePorPagina(pageSize) {
        dispatch(ListarUsuariosSaas({
            pageNumber: 1,
            pageSize: Number(pageSize)
        }));
    }

    return (
        <section className="usuarios-saas-page">

            <header className="usuarios-saas-header">
                <div>
                    <h1>Usuários SaaS</h1>
                    <p>
                        Consulte os usuários responsáveis pela
                        administração da plataforma.
                    </p>
                </div>

                <div className="usuarios-saas-total">
                    <strong>{paginacao.totalRecords}</strong>
                    <span>Usuários cadastrados</span>
                </div>
            </header>

            <form
                className="usuarios-saas-filtros"
                onSubmit={pesquisar}
            >
                <input
                    type="search"
                    value={filtros.searchTerm}
                    onChange={event =>
                        dispatch(
                            AtualizarFiltroUsuariosSaas(
                                "searchTerm",
                                event.target.value
                            )
                        )
                    }
                    placeholder="Pesquisar por nome ou e-mail..."
                />

                <button type="submit" disabled={loading}>
                    Pesquisar
                </button>
            </form>

            {error && (
                <div className="usuarios-saas-error">
                    {error}
                </div>
            )}

            <div className="usuarios-saas-controles">
                <label htmlFor="usuarios-page-size">
                    Usuários por página
                </label>

                <select
                    id="usuarios-page-size"
                    value={paginacao.pageSize}
                    disabled={loading}
                    onChange={event =>
                        alterarQuantidadePorPagina(event.target.value)
                    }
                >
                    <option value={10}>10</option>
                    <option value={25}>25</option>
                    <option value={50}>50</option>
                </select>
            </div>

            <div className="usuarios-saas-tabela-container">
                <table className="usuarios-saas-tabela">
                    <thead>
                        <tr>
                            <th>Nome</th>
                            <th>E-mail</th>
                            <th>Perfil</th>
                            <th>Situação do perfil</th>
                            <th>E-mail confirmado</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="5" className="usuarios-saas-vazio">
                                    Carregando usuários...
                                </td>
                            </tr>
                        ) : usuarios.length === 0 ? (
                            <tr>
                                <td colSpan="5" className="usuarios-saas-vazio">
                                    Nenhum usuário encontrado.
                                </td>
                            </tr>
                        ) : (
                            usuarios.map(usuario => (
                                <tr key={usuario.id}>
                                    <td>{usuario.nome || "-"}</td>
                                    <td>{usuario.email || "-"}</td>
                                    <td>{usuario.role || "-"}</td>
                                    <td>
                                        <span className={
                                            usuario.roleAtiva
                                                ? "usuario-status ativo"
                                                : "usuario-status inativo"
                                        }>
                                            {usuario.roleAtiva
                                                ? "Ativo"
                                                : "Inativo"}
                                        </span>
                                    </td>
                                    <td>
                                        <span className={
                                            usuario.emailConfirmado
                                                ? "usuario-status ativo"
                                                : "usuario-status pendente"
                                        }>
                                            {usuario.emailConfirmado
                                                ? "Confirmado"
                                                : "Pendente"}
                                        </span>
                                    </td>
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
            </div>

            <footer className="usuarios-saas-paginacao">
                <span>
                    Página {paginacao.pageNumber} de{" "}
                    {Math.max(paginacao.totalPages, 1)}
                    {" · "}
                    {paginacao.totalRecords} registros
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
