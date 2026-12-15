
import React, { useEffect, useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import { RoleSaasService } from "../../services/RoleSaasService";
import { usePermissions } from "../../hooks/usePermissions";

import "../../assets/css/RoleSaasFormularioPage.css";

const MODULOS = {
    dashboard: "Dashboard",
    empresa: "Empresas",
    plano: "Planos",
    modulo: "Módulos",
    assinatura: "Assinaturas",
    fatura: "Faturas",
    pagamento: "Pagamentos",
    usuario: "Usuários"
};

function obterModulo(codigo) {
    const prefixo = String(codigo || "").split(".")[0];

    return {
        codigo: prefixo,
        nome: MODULOS[prefixo] || (
            prefixo
                ? prefixo.charAt(0).toUpperCase() + prefixo.slice(1)
                : "Outras permissões"
        )
    };
}

function agruparPermissoes(permissoes) {
    const grupos = permissoes.reduce((resultado, permissao) => {
        const modulo = obterModulo(permissao.codigo);

        if (!resultado[modulo.codigo]) {
            resultado[modulo.codigo] = {
                ...modulo,
                permissoes: []
            };
        }

        resultado[modulo.codigo].permissoes.push(permissao);

        return resultado;
    }, {});

    return Object.values(grupos).sort((a, b) =>
        a.nome.localeCompare(b.nome, "pt-BR")
    );
}

export function RoleSaasFormularioPage() {
    const navigate = useNavigate();
    const { hasPermission } = usePermissions();

    const [nome, setNome] = useState("");
    const [descricao, setDescricao] = useState("");

    const [permissoes, setPermissoes] = useState([]);
    const [permissoesSelecionadas, setPermissoesSelecionadas] = useState([]);

    const [pesquisa, setPesquisa] = useState("");

    const [carregando, setCarregando] = useState(true);
    const [salvando, setSalvando] = useState(false);

    const [erro, setErro] = useState(null);

    const podeCriar = hasPermission("usuario.visualizar");
const { roleId } = useParams();

const modoEdicao = Boolean(roleId);
    useEffect(() => {
    let ativo = true;

    async function carregarDados() {
        setCarregando(true);
        setErro(null);

        try {
            const catalogo =
                await RoleSaasService.listarPermissoes();

            if (!ativo) return;

            const listaPermissoes = Array.isArray(catalogo)
                ? catalogo
                : [];

            setPermissoes(listaPermissoes);

            if (modoEdicao) {
                const role =
                    await RoleSaasService.obterPorId(roleId);

                if (!ativo) return;

                if (role.ehSistema) {
                    setErro(
                        "Roles de sistema não podem ser editadas."
                    );
                    return;
                }

                setNome(role.nome || "");
                setDescricao(role.descricao || "");

                setPermissoesSelecionadas(
                    (role.permissoes || [])
                        .filter(permissao => permissao.selecionada)
                        .map(permissao => permissao.id)
                );
            }
        } catch (error) {
            if (ativo) {
                setErro(
                    error.message ||
                    "Não foi possível carregar os dados do perfil."
                );
            }
        } finally {
            if (ativo) {
                setCarregando(false);
            }
        }
    }

    carregarDados();

    return () => {
        ativo = false;
    };
}, [roleId, modoEdicao]);

    const grupos = useMemo(() => {
        const termo = pesquisa.trim().toLocaleLowerCase("pt-BR");

        const filtradas = permissoes.filter(permissao => {
            if (!termo) return true;

            return [
                permissao.nome,
                permissao.codigo,
                permissao.descricao
            ].some(valor =>
                String(valor || "")
                    .toLocaleLowerCase("pt-BR")
                    .includes(termo)
            );
        });

        return agruparPermissoes(filtradas);
    }, [permissoes, pesquisa]);

    function alternarPermissao(permissaoId) {
        setPermissoesSelecionadas(atual => {
            if (atual.includes(permissaoId)) {
                return atual.filter(id => id !== permissaoId);
            }

            return [...atual, permissaoId];
        });
    }

    function grupoEstaSelecionado(grupo) {
        return grupo.permissoes.length > 0 &&
            grupo.permissoes.every(permissao =>
                permissoesSelecionadas.includes(permissao.id)
            );
    }

    function alternarGrupo(grupo) {
        const idsGrupo = grupo.permissoes.map(permissao => permissao.id);
        const todosSelecionados = grupoEstaSelecionado(grupo);

        setPermissoesSelecionadas(atual => {
            if (todosSelecionados) {
                return atual.filter(id => !idsGrupo.includes(id));
            }

            return [...new Set([...atual, ...idsGrupo])];
        });
    }

    function selecionarTodas() {
        const idsVisiveis = grupos.flatMap(grupo =>
            grupo.permissoes.map(permissao => permissao.id)
        );

        setPermissoesSelecionadas(atual => [
            ...new Set([...atual, ...idsVisiveis])
        ]);
    }

    function limparSelecao() {
        setPermissoesSelecionadas([]);
    }

    async function salvar(event) {
    event.preventDefault();
    setErro(null);

    const nomeNormalizado = nome.trim();

    if (!nomeNormalizado) {
        setErro("Informe o nome do perfil.");
        return;
    }

    if (nomeNormalizado.length > 100) {
        setErro("O nome não pode ultrapassar 100 caracteres.");
        return;
    }

    if (permissoesSelecionadas.length === 0) {
        setErro("Selecione pelo menos uma permissão.");
        return;
    }

    setSalvando(true);

    try {
        const dados = {
            nome: nomeNormalizado,
            descricao: descricao.trim(),
            permissaoIds: permissoesSelecionadas
        };

        if (modoEdicao) {
            await RoleSaasService.atualizar(roleId, dados);
        } else {
            await RoleSaasService.criar(dados);
        }

        navigate("/roles", {
            replace: true,
            state: {
                mensagem: modoEdicao
                    ? "Perfil atualizado com sucesso."
                    : "Perfil criado com sucesso."
            }
        });
    } catch (error) {
        setErro(
            error.message ||
            "Não foi possível salvar o perfil."
        );
    } finally {
        setSalvando(false);
    }
}

    if (!podeCriar) {
        return (
            <section className="role-form-page">
                <div className="role-form-alerta">
                    Você não possui permissão para criar perfis de acesso.
                </div>
            </section>
        );
    }

    return (
        <section className="role-form-page">

            <header className="role-form-header">
                <div>
                    <span className="role-form-breadcrumb">
                        Administração / Segurança / Perfis de acesso / Nova Role
                    </span>

                   <h1>{modoEdicao ? "Editar Role" : "Nova Role"}</h1>

                    <p>
                        Defina o perfil e escolha as permissões que
                        serão concedidas aos usuários associados.
                    </p>
                </div>
            </header>

            <form onSubmit={salvar}>

                <section className="role-form-card">
                    <div className="role-form-section-title">
                        <div>
                            <h2>Dados do perfil</h2>
                            <p>
                                Informe os dados básicos do perfil de acesso.
                            </p>
                        </div>
                    </div>

                    <div className="role-form-campos">
                        <label className="role-form-campo">
                            Nome do perfil
                            <input
                                type="text"
                                value={nome}
                                onChange={event => setNome(event.target.value)}
                                placeholder="Ex.: Operador Financeiro"
                                maxLength={100}
                                required
                            />
                            <small>{nome.length}/100 caracteres</small>
                        </label>

                        <label className="role-form-campo">
                            Descrição
                            <textarea
                                value={descricao}
                                onChange={event =>
                                    setDescricao(event.target.value)
                                }
                                placeholder="Descreva a finalidade deste perfil..."
                                rows={3}
                            />
                        </label>
                    </div>
                </section>

                <section className="role-form-card role-form-permissoes">

                    <div className="role-form-section-title">
                        <div>
                            <h2>Permissões</h2>
                            <p>
                                Selecione as operações que os usuários
                                deste perfil poderão executar.
                            </p>
                        </div>

                        <div className="role-form-contador">
                            <strong>{permissoesSelecionadas.length}</strong>
                            <span>selecionadas</span>
                        </div>
                    </div>

                    <div className="role-form-permissoes-toolbar">
                        <input
                            type="search"
                            value={pesquisa}
                            onChange={event => setPesquisa(event.target.value)}
                            placeholder="Pesquisar permissão..."
                        />

                        <button
                            type="button"
                            className="role-form-link"
                            onClick={selecionarTodas}
                            disabled={carregando || grupos.length === 0}
                        >
                            Selecionar visíveis
                        </button>

                        <button
                            type="button"
                            className="role-form-link"
                            onClick={limparSelecao}
                            disabled={permissoesSelecionadas.length === 0}
                        >
                            Limpar seleção
                        </button>
                    </div>

                    {erro && (
                        <div className="role-form-erro">
                            {erro}
                        </div>
                    )}

                    {carregando ? (
                        <div className="role-form-vazio">
                            Carregando catálogo de permissões...
                        </div>
                    ) : permissoes.length === 0 ? (
                        <div className="role-form-vazio">
                            Nenhuma permissão foi disponibilizada pela API.
                        </div>
                    ) : grupos.length === 0 ? (
                        <div className="role-form-vazio">
                            Nenhuma permissão corresponde à pesquisa.
                        </div>
                    ) : (
                        <div className="role-form-grupos">
                            {grupos.map(grupo => (
                                <article
                                    className="role-form-grupo"
                                    key={grupo.codigo}
                                >
                                    <header className="role-form-grupo-header">
                                        <div>
                                            <h3>{grupo.nome}</h3>
                                            <span>
                                                {grupo.permissoes.length} permissões
                                            </span>
                                        </div>

                                        <label className="role-form-selecionar-grupo">
                                            <input
                                                type="checkbox"
                                                checked={grupoEstaSelecionado(grupo)}
                                                onChange={() => alternarGrupo(grupo)}
                                            />
                                            Selecionar grupo
                                        </label>
                                    </header>

                                    <div className="role-form-opcoes">
                                        {grupo.permissoes.map(permissao => (
                                            <label
                                                className="role-form-permissao"
                                                key={permissao.id}
                                            >
                                                <input
                                                    type="checkbox"
                                                    checked={permissoesSelecionadas.includes(
                                                        permissao.id
                                                    )}
                                                    onChange={() =>
                                                        alternarPermissao(permissao.id)
                                                    }
                                                />

                                                <span className="role-form-permissao-texto">
                                                    <strong>{permissao.nome}</strong>
                                                    <small>
                                                        {permissao.descricao}
                                                    </small>
                                                    <code>{permissao.codigo}</code>
                                                </span>
                                            </label>
                                        ))}
                                    </div>
                                </article>
                            ))}
                        </div>
                    )}

                </section>

                <footer className="role-form-acoes">
                    <button
                        type="button"
                        className="role-form-btn-secondary"
                        onClick={() => navigate("/roles")}
                        disabled={salvando}
                    >
                        Cancelar
                    </button>

                    <button
                        type="submit"
                        className="role-form-btn-primary"
                        disabled={
                            salvando ||
                            carregando ||
                            permissoes.length === 0
                        }
                    >
                        {salvando ? "Salvando..." : "Salvar Role"}
                    </button>
                </footer>

            </form>
        </section>
    );
}
