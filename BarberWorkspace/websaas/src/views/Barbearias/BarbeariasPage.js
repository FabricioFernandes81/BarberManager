
import React, { useCallback, useEffect, useState } from "react";
import { EmpresaService } from "../../services/EmpresaService";
import "../../assets/css/BarbeariasPage.css";

export function BarbeariasPage() {
    const [barbearias, setBarbearias] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    const [searchTerm, setSearchTerm] = useState("");
    const [pageNumber, setPageNumber] = useState(1);
    const [pageSize] = useState(10);

    const [pagination, setPagination] = useState({
        totalPages: 0,
        totalRecords: 0
    });

    const carregarBarbearias = useCallback(async () => {
        setLoading(true);
        setError("");

        try {
            const response = await EmpresaService.listar({
                pageNumber,
                pageSize,
                searchTerm
            });

            setBarbearias(response?.data ?? []);

            setPagination({
                totalPages: response?.totalPages ?? 0,
                totalRecords: response?.totalRecords ?? 0
            });
        } catch (err) {
            setError(
                err.message || "Não foi possível carregar as barbearias."
            );
            setBarbearias([]);
        } finally {
            setLoading(false);
        }
    }, [pageNumber, pageSize, searchTerm]);

    useEffect(() => {
        carregarBarbearias();
    }, [carregarBarbearias]);

    function pesquisar(event) {
        event.preventDefault();
        setPageNumber(1);
        carregarBarbearias();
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
                    <strong>{pagination.totalRecords}</strong>
                    <span>Barbearias cadastradas</span>
                </div>
            </header>

            <form
                className="barbearias-search"
                onSubmit={pesquisar}
            >
                <input
                    type="search"
                    value={searchTerm}
                    onChange={(event) => {
                        setSearchTerm(event.target.value);
                    }}
                    placeholder="Pesquisar por nome ou CNPJ..."
                />

                <button type="submit" disabled={loading}>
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
                            barbearias.map((empresa) => (
                                <tr key={empresa.id}>
                                    <td>{empresa.nameFantasia}</td>
                                    <td>{formatarCnpj(empresa.cnpj)}</td>
                                    <td>{empresa.plano || "-"}</td>
                                    <td>
                                        {empresa.statusAssinatura || "-"}
                                    </td>
                                    <td>
                                        <span className={`status-badge ${classeStatus(empresa.status)}`}>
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
                    Página {pageNumber} de {pagination.totalPages || 1}
                </span>

                <div>
                    <button
                        type="button"
                        disabled={pageNumber <= 1 || loading}
                        onClick={() => setPageNumber((page) => page - 1)}
                    >
                        Anterior
                    </button>

                    <button
                        type="button"
                        disabled={
                            loading ||
                            pageNumber >= pagination.totalPages
                        }
                        onClick={() => setPageNumber((page) => page + 1)}
                    >
                        Próxima
                    </button>
                </div>
            </footer>

        </section>
    );
}
