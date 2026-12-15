
import React, { useEffect, useState } from "react";
import { useLocation, useNavigate, useParams } from "react-router-dom";

import { UsuarioSaasService } from "../../services/UsuarioSaasService";
import { RoleSaasService } from "../../services/RoleSaasService";
import { usePermissions } from "../../hooks/usePermissions";

import "../../assets/css/UsuarioSaasFormularioPage.css";

const FORM_INICIAL = {
    nome: "",
    email: "",
    telefone: "",
    senha: "",
    roleId: ""
};

export function UsuarioSaasFormularioPage() {
    const navigate = useNavigate();
    const location = useLocation();
    const { usuarioId } = useParams();

    const { hasPermission } = usePermissions();

    const modoEdicao = Boolean(usuarioId);
    const usuario = location.state?.usuario || null;

    const podeCriar = hasPermission("usuario.criar");
    const podeEditar = hasPermission("usuario.editar");

    const [formulario, setFormulario] = useState(FORM_INICIAL);
    const [roles, setRoles] = useState([]);

    const [carregando, setCarregando] = useState(true);
    const [salvando, setSalvando] = useState(false);
    const [erro, setErro] = useState(null);

    useEffect(() => {
        let ativo = true;

        async function carregarDados() {
            setCarregando(true);
            setErro(null);

            try {
                if (modoEdicao && !usuario) {
                    throw new Error(
                        "Não foi possível recuperar os dados do usuário. Volte à listagem e selecione o usuário novamente."
                    );
                }

                const rolesDisponiveis =
                    await RoleSaasService.listarDisponiveis();

                if (!ativo) return;

                setRoles(rolesDisponiveis);

                if (modoEdicao) {
                    const roleAtual = rolesDisponiveis.find(
                        role =>
                            role.nome?.toLowerCase() ===
                            usuario.role?.toLowerCase()
                    );

                    setFormulario({
                        nome: usuario.nome || "",
                        email: usuario.email || "",
                        telefone: usuario.telefone || "",
                        senha: "",
                        roleId: roleAtual?.id || ""
                    });
                }
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível carregar os dados do formulário."
                    );
                }
            } finally {
                if (ativo) setCarregando(false);
            }
        }

        carregarDados();

        return () => {
            ativo = false;
        };
    }, [modoEdicao, usuario]);

    function atualizarCampo(campo, valor) {
        setFormulario(atual => ({
            ...atual,
            [campo]: valor
        }));
    }

    async function salvar(event) {
        event.preventDefault();
        setErro(null);

        if (!formulario.roleId) {
            setErro("Selecione um perfil de acesso.");
            return;
        }

        if (!modoEdicao && !formulario.senha.trim()) {
            setErro("Informe a senha inicial do usuário.");
            return;
        }

        setSalvando(true);

        try {
            if (modoEdicao) {
                await UsuarioSaasService.atualizar(usuarioId, {
                    nome: formulario.nome.trim(),
                    email: formulario.email.trim(),
                    telefone: formulario.telefone.trim(),
                    roleId: formulario.roleId
                });
            } else {
                await UsuarioSaasService.criar({
                    nome: formulario.nome.trim(),
                    email: formulario.email.trim(),
                    telefone: formulario.telefone.trim() || null,
                    senha: formulario.senha,
                    roleId: formulario.roleId
                });
            }

            navigate("/operadores", {
                replace: true,
                state: {
                    mensagem: modoEdicao
                        ? "Usuário atualizado com sucesso."
                        : "Usuário cadastrado com sucesso."
                }
            });
        } catch (error) {
            setErro(
                error.message ||
                "Não foi possível salvar o usuário."
            );
        } finally {
            setSalvando(false);
        }
    }

    if (!modoEdicao && !podeCriar) {
        return (
            <section className="usuario-form-page">
                <div className="usuario-form-erro">
                    Você não possui permissão para cadastrar usuários.
                </div>
            </section>
        );
    }

    if (modoEdicao && !podeEditar) {
        return (
            <section className="usuario-form-page">
                <div className="usuario-form-erro">
                    Você não possui permissão para editar usuários.
                </div>
            </section>
        );
    }

    return (
        <section className="usuario-form-page">

            <header className="usuario-form-header">
                <div>
                    <span className="usuario-form-breadcrumb">
                        Administração / Operadores / Usuários SaaS
                    </span>

                    <h1>
                        {modoEdicao
                            ? "Editar usuário"
                            : "Novo usuário"}
                    </h1>

                    <p>
                        {modoEdicao
                            ? "Atualize os dados e o perfil de acesso do usuário."
                            : "Cadastre um novo usuário interno da plataforma."}
                    </p>
                </div>
            </header>

            {carregando ? (
                <div className="usuario-form-card">
                    Carregando dados...
                </div>
            ) : (
                <form
                    className="usuario-form-card"
                    onSubmit={salvar}
                >
                    {erro && (
                        <div className="usuario-form-erro">
                            {erro}
                        </div>
                    )}

                    <div className="usuario-form-section">
                        <h2>Dados do usuário</h2>
                        <p>Informações de identificação e contato.</p>
                    </div>

                    <div className="usuario-form-campos">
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
                    </div>

                    <div className="usuario-form-section">
                        <h2>Perfil de acesso</h2>
                        <p>
                            Defina as permissões que serão concedidas
                            ao usuário por meio de sua Role.
                        </p>
                    </div>

                    <label className="usuario-form-campo-role">
                        Perfil
                        <select
                            value={formulario.roleId}
                            onChange={event =>
                                atualizarCampo("roleId", event.target.value)
                            }
                            required
                            disabled={roles.length === 0}
                        >
                            <option value="">
                                Selecione um perfil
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

                    {roles.length === 0 && (
                        <p className="usuario-form-aviso">
                            Nenhum perfil SaaS ativo e disponível foi encontrado.
                            Cadastre ou ative um perfil antes de continuar.
                        </p>
                    )}

                    <footer className="usuario-form-acoes">
                        <button
                            type="button"
                            className="usuario-form-btn-secondary"
                            onClick={() => navigate("/operadores")}
                            disabled={salvando}
                        >
                            Cancelar
                        </button>

                        <button
                            type="submit"
                            className="usuario-form-btn-primary"
                            disabled={salvando || roles.length === 0}
                        >
                            {salvando
                                ? "Salvando..."
                                : modoEdicao
                                    ? "Salvar alterações"
                                    : "Cadastrar usuário"}
                        </button>
                    </footer>
                </form>
            )}
        </section>
    );
}
