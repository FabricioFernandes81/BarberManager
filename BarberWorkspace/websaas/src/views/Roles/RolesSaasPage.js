
import React, { useCallback, useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import { RoleSaasService } from "../../services/RoleSaasService";
import { usePermissions } from "../../hooks/usePermissions";

import "../../assets/css/RolesSaasPage.css";

const PAGINACAO_INICIAL = {
    pageNumber: 1,
    pageSize: 10,
    totalPages: 1,
    totalRecords: 0
};

function normalizarResposta(response) {
    const dados = response?.data ?? [];

    return {
        roles: Array.isArray(dados) ? dados : [],
        paginacao: {
            pageNumber: response?.pageNumber ?? 1,
            pageSize: response?.pageSize ?? 10,
            totalPages: response?.totalPages ?? 1,
            totalRecords: response?.totalRecords ?? dados.length
        }
    };
}

export function RolesSaasPage() {
    const navigate = useNavigate();
    const { hasPermission } = usePermissions();

    const [roles, setRoles] = useState([]);
    const [paginacao, setPaginacao] = useState(PAGINACAO_INICIAL);

    const [pesquisa, setPesquisa] = useState("");
    const [termoAplicado, setTermoAplicado] = useState("");

    const [loading, setLoading] = useState(true);
    const [erro, setErro] = useState(null);
    const [alterandoStatusId, setAlterandoStatusId] = useState(null);

    const podeVisualizar = hasPermission("usuario.visualizar");
    const podeGerenciar = hasPermission("usuario.visualizar");

    const carregarRoles = useCallback(async ({
        pageNumber = 1,
        pageSize = paginacao.pageSize,
        searchTerm = termoAplicado
    } = {}) => {
        setLoading(true);
        setErro(null);

        try {
            const response = await RoleSaasService.listar({
                pageNumber,
                pageSize,
                searchTerm
            });

            const resultado = normalizarResposta(response);

            setRoles(resultado.roles);
            setPaginacao(resultado.paginacao);
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível carregar os perfis de acesso."
            );
        } finally {
            setLoading(false);
        }
    }, [paginacao.pageSize, termoAplicado]);

    useEffect(() => {
        carregarRoles({
            pageNumber: 1,
            pageSize: 10,
            searchTerm: ""
        });
    }, []);

    function pesquisar(event) {
        event.preventDefault();

        setTermoAplicado(pesquisa.trim());

        carregarRoles({
            pageNumber: 1,
            pageSize: paginacao.pageSize,
            searchTerm: pesquisa.trim()
        });
    }

    function alterarPagina(pageNumber) {
        if (
            loading ||
            pageNumber < 1 ||
            pageNumber > paginacao.totalPages
        ) {
            return;
        }

        carregarRoles({ pageNumber });
    }

    async function alternarStatus(role) {
        if (role.ehSistema || alterandoStatusId) {
            return;
        }

        const novoStatus = !role.ativo;
        const acao = novoStatus ? "ativar" : "desativar";

        const confirmado = window.confirm(
            `Deseja realmente ${acao} o perfil "${role.nome}"?`
        );

        if (!confirmado) return;

        setAlterandoStatusId(role.id);

        try {
            await RoleSaasService.alterarStatus(
                role.id,
                novoStatus
            );

            await carregarRoles();
        } catch (error) {
            window.alert(
                error.message ||
                "Não foi possível alterar o status do perfil."
            );
        } finally {
            setAlterandoStatusId(null);
        }
    }

    if (!podeVisualizar) {
        return (
            <section className="roles-saas-page">
                <div className="roles-saas-alerta">
                    Você não possui permissão para visualizar os perfis de acesso.
                </div>
            </section>
        );
    }

    return (
        <section className="roles-saas-page">

            <header className="roles-saas-header">
                <div>
                    <span className="roles-saas-breadcrumb">
                        Administração / Segurança / Perfis de acesso
                    </span>

                    <h1>Perfis de acesso</h1>

                    <p>
                        Gerencie os perfis e as permissões dos usuários
                        internos da plataforma.
                    </p>
                </div>

                <div className="roles-saas-header-acoes">
                    <div className="roles-saas-total">
                        <strong>{paginacao.totalRecords}</strong>
                        <span>Perfis cadastrados</span>
                    </div>

                    {podeGerenciar && (
                        <button
                            type="button"
                            className="roles-saas-btn-primary"
                            onClick={() => navigate("/roles/novo")}
                        >
                            <span aria-hidden="true">+</span>
                            Nova Role
                        </button>
                    )}
                </div>
            </header>

            <form
                className="roles-saas-filtros"
                onSubmit={pesquisar}
            >
                <div className="roles-saas-busca">
                    <span aria-hidden="true">⌕</span>

                    <input
                        type="search"
                        value={pesquisa}
                        onChange={event => setPesquisa(event.target.value)}
                        placeholder="Pesquisar perfil pelo nome ou descrição..."
                    />
                </div>

                <button
                    type="submit"
                    disabled={loading}
                    className="roles-saas-btn-secondary"
                >
                    Pesquisar
                </button>
            </form>

            {erro && (
                <div className="roles-saas-erro">
                    <span>{erro}</span>

                    <button
                        type="button"
                        onClick={() => carregarRoles()}
                        disabled={loading}
                    >
                        Tentar novamente
                    </button>
                </div>
            )}

            <div className="roles-saas-resumo">
                <span>
                    Exibindo <strong>{roles.length}</strong> de{" "}
                    <strong>{paginacao.totalRecords}</strong> perfis
                </span>

                <label>
                    Itens por página

                    <select
                        value={paginacao.pageSize}
                        disabled={loading}
                        onChange={event =>
                            carregarRoles({
                                pageNumber: 1,
                                pageSize: Number(event.target.value)
                            })
                        }
                    >
                        <option value={10}>10</option>
                        <option value={25}>25</option>
                        <option value={50}>50</option>
                    </select>
                </label>
            </div>

            <div className="roles-saas-lista">

                {loading ? (
                    <div className="roles-saas-vazio">
                        Carregando perfis de acesso...
                    </div>
                ) : roles.length === 0 ? (
                    <div className="roles-saas-vazio">
                        <strong>Nenhum perfil encontrado</strong>
                        <span>
                            Verifique os filtros ou cadastre uma nova Role.
                        </span>
                    </div>
                ) : (
                    roles.map(role => (
                        <article
                            className="roles-saas-card"
                            key={role.id}
                        >
                            <div className="roles-saas-card-principal">
                                <div className="roles-saas-card-titulo">
                                    <h2>{role.nome}</h2>

                                    {role.ehSistema && (
                                        <span className="roles-saas-selo sistema">
                                            Sistema
                                        </span>
                                    )}

                                    {!role.ehSistema && (
                                        <span className="roles-saas-selo personalizado">
                                            Personalizada
                                        </span>
                                    )}
                                </div>

                                <p>
                                    {role.descricao ||
                                        "Nenhuma descrição informada."}
                                </p>

                                <div className="roles-saas-indicadores">
                                    <span>
                                        <strong>
                                            {role.quantidadePermissoes ?? 0}
                                        </strong>
                                        permissões
                                    </span>

                                    <span>
                                        <strong>
                                            {role.quantidadeUsuarios ?? 0}
                                        </strong>
                                        usuários
                                    </span>

                                    <span className={
                                        role.ativo
                                            ? "roles-saas-status ativo"
                                            : "roles-saas-status inativo"
                                    }>
                                        {role.ativo ? "Ativa" : "Inativa"}
                                    </span>
                                </div>
                            </div>

                            <div className="roles-saas-card-acoes">
                                <button
                                    type="button"
                                    className="roles-saas-link"
                                    onClick={() =>
                                        navigate(`/roles/${role.id}`)
                                    }
                                >
                                    Visualizar
                                </button>

                                {!role.ehSistema && (
                                    <>
                                        <button
                                            type="button"
                                            className="roles-saas-btn-secondary"
                                            onClick={() =>
                                                navigate(`/roles/${role.id}/editar`)
                                            }
                                        >
                                            Editar
                                        </button>

                                        <button
                                            type="button"
                                            className={
                                                role.ativo
                                                    ? "roles-saas-btn-danger"
                                                    : "roles-saas-btn-success"
                                            }
                                            disabled={
                                                alterandoStatusId === role.id
                                            }
                                            onClick={() => alternarStatus(role)}
                                        >
                                            {alterandoStatusId === role.id
                                                ? "Aguarde..."
                                                : role.ativo
                                                    ? "Desativar"
                                                    : "Ativar"}
                                        </button>
                                    </>
                                )}
                            </div>
                        </article>
                    ))
                )}
            </div>

            <footer className="roles-saas-paginacao">
                <span>
                    Página {paginacao.pageNumber} de{" "}
                    {Math.max(paginacao.totalPages, 1)}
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

        </section>
    );
}
