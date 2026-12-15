
import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate } from "react-router-dom";

import {
    ListarUsuariosSaas,
    AtualizarFiltroUsuariosSaas
} from "../../action/action.UsuariosSaas";

import { UsuarioSaasService } from "../../services/UsuarioSaasService";
import { RoleSaasService } from "../../services/RoleSaasService";
import { usePermissions } from "../../hooks/usePermissions";

import "../../assets/css/UsuariosSaasPage.css";

const FORM_INICIAL = {
    nome: "",
    email: "",
    telefone: "",
    senha: "",
    roleId: ""
};

export function UsuariosSaasPage() {
    const dispatch = useDispatch();
const navigate = useNavigate();
    const {
        usuarios,
        loading,
        error,
        filtros,
        paginacao
    } = useSelector(state => state.UsuariosSaas);

    const { hasPermission } = usePermissions();

    const podeCriar = hasPermission("usuario.criar");
    const podeEditar = hasPermission("usuario.editar");
    const podeAlterarStatus = hasPermission("usuario.alterar_status");

    const [modalAberto, setModalAberto] = useState(false);
    const [modoEdicao, setModoEdicao] = useState(false);
    const [usuarioSelecionado, setUsuarioSelecionado] = useState(null);

    const [formulario, setFormulario] = useState(FORM_INICIAL);
    const [roles, setRoles] = useState([]);

    const [carregandoRoles, setCarregandoRoles] = useState(false);
    const [salvando, setSalvando] = useState(false);
    const [alterandoStatusId, setAlterandoStatusId] = useState(null);

    const [erroFormulario, setErroFormulario] = useState(null);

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

    function atualizarCampo(campo, valor) {
        setFormulario(atual => ({
            ...atual,
            [campo]: valor
        }));
    }

    async function abrirModal(usuario = null) {
        setErroFormulario(null);
        setUsuarioSelecionado(usuario);
        setModoEdicao(Boolean(usuario));

        setFormulario({
            ...FORM_INICIAL,
            nome: usuario?.nome || "",
            email: usuario?.email || "",
            telefone: usuario?.telefone || ""
        });

        setModalAberto(true);
        setCarregandoRoles(true);

        try {
            const rolesDisponiveis =
                await RoleSaasService.listarDisponiveis();

            setRoles(rolesDisponiveis);

            if (usuario) {
                const roleAtual = rolesDisponiveis.find(
                    role =>
                        role.nome?.toLowerCase() ===
                        usuario.role?.toLowerCase()
                );

                setFormulario(atual => ({
                    ...atual,
                    roleId: roleAtual?.id || ""
                }));
            }
        } catch (error) {
            setErroFormulario(
                error.message ||
                "Não foi possível carregar os perfis disponíveis."
            );
        } finally {
            setCarregandoRoles(false);
        }
    }

    function fecharModal() {
        if (salvando) return;

        setModalAberto(false);
        setUsuarioSelecionado(null);
        setFormulario(FORM_INICIAL);
        setErroFormulario(null);
    }

    async function salvarUsuario(event) {
        event.preventDefault();
        setErroFormulario(null);

        if (!formulario.roleId) {
            setErroFormulario("Selecione um perfil de acesso.");
            return;
        }

        if (!modoEdicao && !formulario.senha.trim()) {
            setErroFormulario("Informe a senha inicial do usuário.");
            return;
        }

        setSalvando(true);

        try {
            if (modoEdicao) {
                await UsuarioSaasService.atualizar(
                    usuarioSelecionado.id,
                    {
                        nome: formulario.nome.trim(),
                        email: formulario.email.trim(),
                        telefone: formulario.telefone.trim(),
                        roleId: formulario.roleId
                    }
                );
            } else {
                await UsuarioSaasService.criar({
                    nome: formulario.nome.trim(),
                    email: formulario.email.trim(),
                    telefone: formulario.telefone.trim() || null,
                    senha: formulario.senha,
                    roleId: formulario.roleId
                });
            }

            fecharModal();

            dispatch(ListarUsuariosSaas());
        } catch (error) {
            setErroFormulario(
                error.message ||
                "Não foi possível salvar o usuário."
            );
        } finally {
            setSalvando(false);
        }
    }

    async function alterarStatus(usuario) {
        const novoStatus = !usuario.ativo;

        const acao = novoStatus
            ? "ativar"
            : "desativar";

        const confirmado = window.confirm(
            `Deseja realmente ${acao} o usuário ${usuario.nome || usuario.email}?`
        );

        if (!confirmado) return;

        setAlterandoStatusId(usuario.id);

        try {
            await UsuarioSaasService.alterarStatus(
                usuario.id,
                novoStatus
            );

            dispatch(ListarUsuariosSaas());
        } catch (error) {
            window.alert(
                error.message ||
                "Não foi possível alterar o status do usuário."
            );
        } finally {
            setAlterandoStatusId(null);
        }
    }

    return (
        <section className="usuarios-saas-page">

            <header className="usuarios-saas-header">
                <div>
                    <h1>Usuários SaaS</h1>
                    <p>
                        Consulte e gerencie os usuários responsáveis
                        pela administração da plataforma.
                    </p>
                </div>

                <div className="usuarios-saas-header-acoes">
                    <div className="usuarios-saas-total">
                        <strong>{paginacao.totalRecords}</strong>
                        <span>Usuários cadastrados</span>
                    </div>

                    {podeCriar && (
                        <button
                            type="button"
                            className="usuarios-saas-btn-primary"
                           onClick={() => navigate("/operadores/novo")}
                        >
                            Novo usuário
                        </button>
                    )}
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
                            <th>Status do usuário</th>
                            <th>Status do perfil</th>
                            <th>E-mail confirmado</th>
                            {(podeEditar || podeAlterarStatus) && (
                                <th>Ações</th>
                            )}
                        </tr>
                    </thead>

                    <tbody>
                        {loading ? (
                            <tr>
                                <td
                                    colSpan={podeEditar || podeAlterarStatus ? 7 : 6}
                                    className="usuarios-saas-vazio"
                                >
                                    Carregando usuários...
                                </td>
                            </tr>
                        ) : usuarios.length === 0 ? (
                            <tr>
                                <td
                                    colSpan={podeEditar || podeAlterarStatus ? 7 : 6}
                                    className="usuarios-saas-vazio"
                                >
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
                                            usuario.ativo
                                                ? "usuario-status ativo"
                                                : "usuario-status inativo"
                                        }>
                                            {usuario.ativo
                                                ? "Ativo"
                                                : "Inativo"}
                                        </span>
                                    </td>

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

                                    {(podeEditar || podeAlterarStatus) && (
                                        <td>
                                            <div className="usuarios-saas-acoes">
                                                {podeEditar && (
                                                    <button
                                                        type="button"
                                                        className="usuarios-saas-btn-secondary"
                                                       onClick={() =>
                                                            navigate(`/operadores/${usuario.id}/editar`)}

                                                    >
                                                        Editar
                                                    </button>
                                                )}

                                                {podeAlterarStatus && (
                                                    <button
                                                        type="button"
                                                        className={
                                                            usuario.ativo
                                                                ? "usuarios-saas-btn-danger"
                                                                : "usuarios-saas-btn-success"
                                                        }
                                                        disabled={
                                                            alterandoStatusId === usuario.id
                                                        }
                                                        onClick={() => alterarStatus(usuario)}
                                                    >
                                                        {alterandoStatusId === usuario.id
                                                            ? "Aguarde..."
                                                            : usuario.ativo
                                                                ? "Desativar"
                                                                : "Ativar"}
                                                    </button>
                                                )}
                                            </div>
                                        </td>
                                    )}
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

            {modalAberto && (
                <div className="usuarios-saas-modal-overlay">
                    <div
                        className="usuarios-saas-modal"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="usuarios-saas-modal-titulo"
                    >
                        <header className="usuarios-saas-modal-header">
                            <div>
                                <h2 id="usuarios-saas-modal-titulo">
                                    {modoEdicao
                                        ? "Editar usuário SaaS"
                                        : "Novo usuário SaaS"}
                                </h2>

                                <p>
                                    {modoEdicao
                                        ? "Atualize os dados e o perfil de acesso."
                                        : "Cadastre um novo usuário interno da plataforma."}
                                </p>
                            </div>

                            <button
                                type="button"
                                onClick={fecharModal}
                                disabled={salvando}
                                aria-label="Fechar"
                            >
                                ×
                            </button>
                        </header>

                        <form
                            className="usuarios-saas-formulario"
                            onSubmit={salvarUsuario}
                        >
                            {erroFormulario && (
                                <div className="usuarios-saas-error">
                                    {erroFormulario}
                                </div>
                            )}

                            <label>
                                Nome
                                <input
                                    type="text"
                                    value={formulario.nome}
                                    onChange={event =>
                                        atualizarCampo("nome", event.target.value)
                                    }
                                    maxLength={150}
                                    required
                                />
                            </label>

                            <label>
                                E-mail
                                <input
                                    type="email"
                                    value={formulario.email}
                                    onChange={event =>
                                        atualizarCampo("email", event.target.value)
                                    }
                                    required
                                />
                            </label>

                            <label>
                                Telefone
                                <input
                                    type="tel"
                                    value={formulario.telefone}
                                    onChange={event =>
                                        atualizarCampo("telefone", event.target.value)
                                    }
                                />
                            </label>

                            {!modoEdicao && (
                                <label>
                                    Senha inicial
                                    <input
                                        type="password"
                                        value={formulario.senha}
                                        onChange={event =>
                                            atualizarCampo("senha", event.target.value)
                                        }
                                        autoComplete="new-password"
                                        required
                                    />
                                </label>
                            )}

                            <label>
                                Perfil de acesso
                                <select
                                    value={formulario.roleId}
                                    onChange={event =>
                                        atualizarCampo("roleId", event.target.value)
                                    }
                                    disabled={carregandoRoles}
                                    required
                                >
                                    <option value="">
                                        {carregandoRoles
                                            ? "Carregando perfis..."
                                            : "Selecione um perfil"}
                                    </option>

                                    {roles.map(role => (
                                        <option
                                            key={role.id}
                                            value={role.id}
                                        >
                                            {role.nome}
                                        </option>
                                    ))}
                                </select>
                            </label>

                            {!carregandoRoles && roles.length === 0 && (
                                <p className="usuarios-saas-aviso">
                                    Nenhum perfil SaaS ativo e disponível foi encontrado.
                                    Cadastre ou ative um perfil antes de continuar.
                                </p>
                            )}

                            <footer className="usuarios-saas-modal-acoes">
                                <button
                                    type="button"
                                    className="usuarios-saas-btn-secondary"
                                    onClick={fecharModal}
                                    disabled={salvando}
                                >
                                    Cancelar
                                </button>

                                <button
                                    type="submit"
                                    className="usuarios-saas-btn-primary"
                                    disabled={
                                        salvando ||
                                        carregandoRoles ||
                                        roles.length === 0
                                    }
                                >
                                    {salvando
                                        ? "Salvando..."
                                        : modoEdicao
                                            ? "Salvar alterações"
                                            : "Cadastrar usuário"}
                                </button>
                            </footer>
                        </form>
                    </div>
                </div>
            )}

        </section>
    );
}
