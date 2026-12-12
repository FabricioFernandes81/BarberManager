
import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
    ListarBarbearias,
    AtualizarFiltroBarbearias,
    AlterarAcessoBarbearia,
    LimparResultadoAcessoBarbearia
} from "../../action/action.Barbearias";

import "../../assets/css/BarbeariasPage.css";

export function BarbeariasPage() {
    const dispatch = useDispatch();
    const [searchParams, setSearchParams] = useSearchParams();

    const statusUrl = searchParams.get("status") || "";

    const statusPermitidos = [
        "Ativo",
        "Suspenso",
        "Inativo"
    ];

    const statusInicial = statusPermitidos.includes(statusUrl)
        ? statusUrl
        : "";


    const {
        barbearias,
        loading,
        error,
        filtros,
        paginacao,
        alteracaoAcesso
    } = useSelector(state => state.Barbearias);

    const [empresaSelecionada, setEmpresaSelecionada] = useState(null);
    const [motivo, setMotivo] = useState("");
    const navigate = useNavigate();

    useEffect(() => {
        dispatch(
            AtualizarFiltroBarbearias("status", statusInicial)
        );

        dispatch(ListarBarbearias({
            pageNumber: 1,
            status: statusInicial
        }));
    }, [dispatch, statusInicial]);

    function pesquisar(event) {
        event.preventDefault();
        dispatch(ListarBarbearias({ pageNumber: 1 }));
    }

    function alterarPagina(pageNumber) {
        if (
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages ||
            loading
        ) {
            return;
        }

        dispatch(ListarBarbearias({ pageNumber }));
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

    function abrirModal(empresa) {
        dispatch(LimparResultadoAcessoBarbearia());
        setMotivo("");
        setEmpresaSelecionada(empresa);
    }

    function fecharModal() {
        if (alteracaoAcesso.loading) return;

        setEmpresaSelecionada(null);
        setMotivo("");
        dispatch(LimparResultadoAcessoBarbearia());
    }

    async function confirmarAlteracao(event) {
        event.preventDefault();

        if (!empresaSelecionada || alteracaoAcesso.loading) {
            return;
        }

        const status = String(
            empresaSelecionada.status || ""
        ).toLowerCase();

        const habilitarAcesso = status.includes("susp");

        if (!habilitarAcesso && !motivo.trim()) {
            return;
        }

        const resultado = await dispatch(
            AlterarAcessoBarbearia(
                empresaSelecionada.id,
                habilitarAcesso,
                habilitarAcesso ? null : motivo.trim()
            )
        );

        if (resultado) {
            setEmpresaSelecionada(null);
            setMotivo("");
        }
    }

    function statusNormalizado(status) {
        return String(status || "").toLowerCase();
    }

    function renderizarAcao(empresa) {
        const status = statusNormalizado(empresa.status);

        if (status.includes("inativ")) {
            return (
                <span className="acao-indisponivel">
                    Empresa inativa
                </span>
            );
        }

        if (status.includes("susp")) {
            return (
                <button
                    type="button"
                    className="btn-habilitar"
                    disabled={alteracaoAcesso.loading}
                    onClick={() => abrirModal(empresa)}
                >
                    Habilitar
                </button>
            );
        }

        if (status.includes("ativ")) {
            return (
                <button
                    type="button"
                    className="btn-suspender"
                    disabled={alteracaoAcesso.loading}
                    onClick={() => abrirModal(empresa)}
                >
                    Suspender
                </button>
            );
        }

        return <span>-</span>;
    }

    const empresaSuspensa = empresaSelecionada
        ? statusNormalizado(empresaSelecionada.status).includes("susp")
        : false;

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
                    onChange={event =>
                        dispatch(
                            AtualizarFiltroBarbearias(
                                "searchTerm",
                                event.target.value
                            )
                        )
                    }
                    placeholder="Pesquisar por nome ou CNPJ..."
                />
                <select
                    value={filtros.status}
                    onChange={event => {
                        const status = event.target.value;

                        dispatch(
                            AtualizarFiltroBarbearias("status", status)
                        );

                        setSearchParams(
                            status ? { status } : {}
                        );
                    }}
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
                <div className="barbearias-error">
                    {error}
                </div>
            )}

            {alteracaoAcesso.mensagem && (
                <div className="barbearias-success">
                    {alteracaoAcesso.mensagem}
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
                            <th>Ações</th>
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td colSpan="6" className="table-message">
                                    Carregando barbearias...
                                </td>
                            </tr>
                        ) : barbearias.length === 0 ? (
                            <tr>
                                <td colSpan="6" className="table-message">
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
                                    <td>
                                        <div className="acoes-barbearia">
                                            <button
                                                type="button"
                                                className="btn-detalhes"
                                                onClick={() =>
                                                    navigate(`/barbearias/${empresa.id}`)
                                                }
                                            >
                                                Detalhes
                                            </button>

                                            {renderizarAcao(empresa)}
                                        </div>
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
                        disabled={loading || paginacao.pageNumber <= 1}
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

            {empresaSelecionada && (
                <div className="modal-overlay">
                    <div
                        className="modal-acesso"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="modal-acesso-titulo"
                    >
                        <h2 id="modal-acesso-titulo">
                            {empresaSuspensa
                                ? "Habilitar acesso"
                                : "Suspender acesso"}
                        </h2>

                        <p>
                            Barbearia:{" "}
                            <strong>
                                {empresaSelecionada.nameFantasia}
                            </strong>
                        </p>

                        {empresaSuspensa ? (
                            <p>
                                Confirma a habilitação do acesso desta
                                barbearia à plataforma?
                            </p>
                        ) : (
                            <div className="campo-motivo">
                                <label htmlFor="motivo-suspensao">
                                    Motivo da suspensão
                                </label>

                                <textarea
                                    id="motivo-suspensao"
                                    value={motivo}
                                    onChange={event =>
                                        setMotivo(event.target.value)
                                    }
                                    placeholder="Informe o motivo da suspensão..."
                                    rows={4}
                                    required
                                />
                            </div>
                        )}

                        {alteracaoAcesso.error && (
                            <div className="barbearias-error">
                                {alteracaoAcesso.error}
                            </div>
                        )}

                        <div className="modal-acesso-acoes">
                            <button
                                type="button"
                                onClick={fecharModal}
                                disabled={alteracaoAcesso.loading}
                            >
                                Cancelar
                            </button>

                            <button
                                type="button"
                                className={
                                    empresaSuspensa
                                        ? "btn-habilitar"
                                        : "btn-suspender"
                                }
                                disabled={
                                    alteracaoAcesso.loading ||
                                    (!empresaSuspensa && !motivo.trim())
                                }
                                onClick={confirmarAlteracao}
                            >
                                {alteracaoAcesso.loading
                                    ? "Processando..."
                                    : empresaSuspensa
                                        ? "Confirmar habilitação"
                                        : "Confirmar suspensão"}
                            </button>
                        </div>
                    </div>
                </div>
            )}

        </section>
    );
}
