
import { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import ProfissionalService from "../../../services/admin/ProfissionalService";
import { useAdminPermissions } from "../../../hooks/useAdminPermissions";

import "./ProfissionalPage.css";

const STATUS = {
    Ativo: "Ativo",
    Inativo: "Inativo",
    Suspenso: "Suspenso"
};

function formatarData(data) {
    if (!data) return "--";

    return new Date(data).toLocaleDateString("pt-BR", {
        timeZone: "UTC"
    });
}

function obterNomeCompleto(profissional) {
    return [
        profissional.nome,
        profissional.sobrenome
    ].filter(Boolean).join(" ");
}

function ProfissionaisPage() {
    const navigate = useNavigate();
    const { hasRole } = useAdminPermissions();

    const ehAdministrador = hasRole("AdministradorBarber");

    const [profissionais, setProfissionais] = useState([]);
    const [pagina, setPagina] = useState(1);
    const [tamanhoPagina] = useState(10);
    const [totalPaginas, setTotalPaginas] = useState(0);

    const [pesquisa, setPesquisa] = useState("");
    const [status, setStatus] = useState("Ativo");

    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState("");

    const carregarProfissionais = useCallback(async () => {
        setCarregando(true);
        setErro("");

        try {
            const resultado =
                await ProfissionalService.listarProfissionais({
                    pageNumber: pagina,
                    pageSize: tamanhoPagina,
                    searchTerm: pesquisa.trim() || null,
                    status: status === "" ? null :
                        status === "Ativo" ? 1 :
                        status === "Suspenso" ? 2 : 3
                });

            setProfissionais(resultado.itens || []);
            setTotalPaginas(resultado.totalPaginas || 0);
        } catch (error) {
            setProfissionais([]);
            setTotalPaginas(0);

            setErro(
                error.message ||
                "Não foi possível carregar os profissionais."
            );
        } finally {
            setCarregando(false);
        }
    }, [pagina, tamanhoPagina, pesquisa, status]);

    useEffect(() => {
        carregarProfissionais();
    }, [carregarProfissionais]);

    function pesquisar(event) {
    event.preventDefault();
    setPagina(1);

    if (pagina === 1) {
        carregarProfissionais();
    }
}

    function abrirNovo() {
        navigate("/admin/profissionais/novo");
    }

    function abrirEdicao(id) {
        navigate(`/admin/profissionais/${id}`);
    }

    return (
        <div className="wb-profissionais">

            <header className="wb-profissionais-header">
                <div>
                    <h1>Profissionais</h1>
                    <p>
                        Gerencie os profissionais e seus serviços.
                    </p>
                </div>

                {ehAdministrador && (
                    <button
                        type="button"
                        className="wb-profissionais-btn-principal"
                        onClick={abrirNovo}
                    >
                        <span className="material-symbols-rounded">
                            person_add
                        </span>
                        Novo profissional
                    </button>
                )}
            </header>

            <section className="wb-profissionais-filtros">
                <form onSubmit={pesquisar}>
                    <div className="wb-profissionais-campo-pesquisa">
                        <span className="material-symbols-rounded">
                            search
                        </span>

                        <input
                            type="search"
                            value={pesquisa}
                            onChange={event =>
                                setPesquisa(event.target.value)
                            }
                            placeholder="Nome, celular, e-mail ou matrícula"
                        />
                    </div>

                    <select
                        value={status}
                        onChange={event => {
                            setStatus(event.target.value);
                            setPagina(1);
                        }}
                        aria-label="Filtrar por status"
                    >
                        <option value="Ativo">Ativos</option>
                        <option value="Suspenso">Suspensos</option>
                        <option value="Inativo">Inativos</option>
                        <option value="">Todos os status</option>
                    </select>

                    <button
                        type="submit"
                        className="wb-profissionais-btn-filtrar"
                    >
                        Pesquisar
                    </button>
                </form>
            </section>

            {erro && (
                <div className="wb-profissionais-erro">
                    <span>{erro}</span>

                    <button
                        type="button"
                        onClick={carregarProfissionais}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            {carregando ? (
                <div className="wb-profissionais-feedback">
                    Carregando profissionais...
                </div>
            ) : !erro && profissionais.length === 0 ? (
                <div className="wb-profissionais-vazio">
                    <span className="material-symbols-rounded">
                        groups
                    </span>

                    <h2>Nenhum profissional encontrado</h2>

                    <p>
                        Não existem profissionais para os filtros informados.
                    </p>
                </div>
            ) : !erro && (
                <>
                    <div className="wb-profissionais-tabela-container">
                        <table className="wb-profissionais-tabela">
                            <thead>
                                <tr>
                                    <th>Profissional</th>
                                    <th>Contato</th>
                                    <th>Cargo</th>
                                    <th>Admissão</th>
                                    <th>Status</th>
                                    <th>Agenda online</th>
                                    {ehAdministrador && <th>Ações</th>}
                                </tr>
                            </thead>

                            <tbody>
                                {profissionais.map(profissional => (
                                    <tr key={profissional.id}>
                                        <td>
                                            <div className="wb-profissionais-identificacao">
                                                {profissional.foto ? (
                                                    <img
                                                        src={profissional.foto}
                                                        alt=""
                                                    />
                                                ) : (
                                                    <span className="wb-profissionais-avatar">
                                                        {profissional.nome
                                                            ?.charAt(0)
                                                            ?.toUpperCase() || "P"}
                                                    </span>
                                                )}

                                                <div>
                                                    <strong>
                                                        {obterNomeCompleto(profissional)}
                                                    </strong>

                                                    <small>
                                                        {profissional.especialidade || "Sem especialidade"}
                                                    </small>
                                                </div>
                                            </div>
                                        </td>

                                        <td>
                                            <span>{profissional.celular}</span>
                                            <small>{profissional.email}</small>
                                        </td>

                                        <td>{profissional.cargo}</td>

                                        <td>
                                            {formatarData(profissional.dataAdmissao)}
                                        </td>

                                        <td>
                                            <span
                                                className={`wb-profissionais-status status-${profissional.status?.toLowerCase()}`}
                                            >
                                                {STATUS[profissional.status] ||
                                                    profissional.status}
                                            </span>
                                        </td>

                                        <td>
                                            {profissional.agendaOnline &&
                                            profissional.exibirAgendamentoOnline
                                                ? "Disponível"
                                                : "Não disponível"}
                                        </td>

                                        {ehAdministrador && (
                                            <td>
                                                <button
                                                    type="button"
                                                    className="wb-profissionais-btn-editar"
                                                    onClick={() =>
                                                        abrirEdicao(profissional.id)
                                                    }
                                                    aria-label={`Editar ${obterNomeCompleto(profissional)}`}
                                                >
                                                    <span className="material-symbols-rounded">
                                                        edit
                                                    </span>
                                                    Editar
                                                </button>
                                            </td>
                                        )}
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>

                    <footer className="wb-profissionais-paginacao">
                        <span>
                            Página {pagina} de {totalPaginas}
                        </span>

                        <div>
                            <button
                                type="button"
                                disabled={pagina <= 1}
                                onClick={() => setPagina(valor => valor - 1)}
                            >
                                Anterior
                            </button>

                            <button
                                type="button"
                                disabled={pagina >= totalPaginas}
                                onClick={() => setPagina(valor => valor + 1)}
                            >
                                Próxima
                            </button>
                        </div>
                    </footer>
                </>
            )}
        </div>
    );
}

export default ProfissionaisPage;
