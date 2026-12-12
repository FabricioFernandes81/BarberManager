
import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate } from "react-router-dom";

import {
    ListarPlanos,
    AtualizarFiltroPlanos,
    LimparErroPlanos
} from "../../action/action.Planos";

import { PlanoService } from "../../services/PlanoService";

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
    const navigate = useNavigate();

    const [alterandoStatus, setAlterandoStatus] = useState(null);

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

    async function alternarStatusPlano(plano) {
        if (alterandoStatus !== null) return;

        const planoId = plano.id;
        const estaAtivo = plano.ativo === "Ativo";

        try {
            setAlterandoStatus(planoId);

            if (estaAtivo) {
                await PlanoService.desativar(planoId);
            } else {
                await PlanoService.reativar(planoId);
            }

            dispatch(ListarPlanos());
        } catch (error) {
            console.error("Erro ao alterar status do plano:", error);

            alert(
                error.message ||
                "Não foi possível alterar o status do plano."
            );
        } finally {
            setAlterandoStatus(null);
        }
    }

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

            <div className="planos-header-acoes">
                <button
                    type="button"
                    className="btn-novo-plano"
                    onClick={() => navigate("/planos/novo")}
                >
                    + Novo plano
                </button>
            </div>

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
                            <th>Ações</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="7" className="planos-table-message">
                                    Carregando planos...
                                </td>
                            </tr>
                        ) : error ? (
                            <tr>
                                <td colSpan="7" className="planos-table-message">
                                    Não foi possível carregar os planos.
                                </td>
                            </tr>
                        ) : planos.length === 0 ? (
                            <tr>
                                <td colSpan="7" className="planos-table-message">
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

                                    <td className="acoes-plano">
                                        <div className="acoes-plano-container">

                                            <button
                                                type="button"
                                                className="btn-acao btn-editar"
                                                title="Editar plano"
                                                aria-label={`Editar plano ${plano.nome}`}
                                                onClick={() =>
                                                    navigate(
                                                        `/planos/${plano.id}/editar`
                                                    )
                                                }
                                            >
                                                <svg
                                                    xmlns="http://www.w3.org/2000/svg"
                                                    width="19"
                                                    height="19"
                                                    viewBox="0 0 24 24"
                                                    fill="none"
                                                    stroke="currentColor"
                                                    strokeWidth="2"
                                                    strokeLinecap="round"
                                                    strokeLinejoin="round"
                                                    aria-hidden="true"
                                                >
                                                    <path d="M12 20h9" />
                                                    <path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L8 18l-4 1 1-4Z" />
                                                </svg>
                                            </button>

                                            <label
                                                className="form-switch-plano"
                                                title={
                                                    plano.ativo === "Ativo"
                                                        ? "Desativar plano"
                                                        : "Ativar plano"
                                                }
                                            >
                                                <input
                                                    type="checkbox"
                                                    checked={plano.ativo === "Ativo"}
                                                    disabled={alterandoStatus === plano.id}
                                                    onChange={() =>
                                                        alternarStatusPlano(plano)
                                                    }
                                                    aria-label={
                                                        plano.ativo === "Ativo"
                                                            ? `Desativar plano ${plano.nome}`
                                                            : `Ativar plano ${plano.nome}`
                                                    }
                                                />

                                                <span className="slider-plano"></span>
                                            </label>

                                        </div>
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
