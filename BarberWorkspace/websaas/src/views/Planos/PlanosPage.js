import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";

import {
    ListarPlanos,
    AtualizarFiltroPlanos,
    LimparErroPlanos
} from "../../action/action.Planos";

import { PlanoService } from "../../services/PlanoService";
import { ModuloService } from "../../services/ModuloService";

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
    const [modoEdicao, setModoEdicao] = useState(false);
    const [planoEditandoId, setPlanoEditandoId] = useState(null);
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

    const [modalAberto, setModalAberto] = useState(false);
    const [salvando, setSalvando] = useState(false);
    const [carregandoModulos, setCarregandoModulos] = useState(false);
    const [erroFormulario, setErroFormulario] = useState("");
    const [modulos, setModulos] = useState([]);

const [alterandoStatus, setAlterandoStatus] = useState(null);

const alternarStatusPlano = async (plano) => {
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
};

    const formularioInicial = {
        nome: "",
        valorMensal: "",
        valorAnual: "",
        limiteProfissionais: 1,
        limiteEmpresas: 1,
        ehTrial: false,
        duracaoTrialDias: 0,
        modulosIds: []
    };

    const [formulario, setFormulario] = useState(formularioInicial);
    async function abrirEdicao(planoId) {
        setErroFormulario("");
        setSalvando(false);
        setCarregandoModulos(true);
        setModoEdicao(true);
        setPlanoEditandoId(planoId);

        try {
            const [detalhes, listaModulos] = await Promise.all([
                PlanoService.obterDetalhes(planoId),
                ModuloService.listarAtivos()
            ]);

            const modulosDisponiveis = Array.isArray(listaModulos)
                ? listaModulos
                : [];

            setModulos(modulosDisponiveis);

            setFormulario({
                nome: detalhes.nome || "",
                valorMensal: String(detalhes.valorMensal ?? 0),
                valorAnual: String(detalhes.valorAnual ?? 0),
                limiteProfissionais: detalhes.limiteProfissionais,
                limiteEmpresas: detalhes.limiteEmpresas,
                ehTrial: detalhes.ehTrial,
                duracaoTrialDias: detalhes.duracaoTrialDias,
                modulosIds: (detalhes.modulos || []).map(modulo => modulo.id)
            });

            setModalAberto(true);
        } catch (error) {
            setErroFormulario(
                error.message || "Não foi possível carregar os dados do plano."
            );
        } finally {
            setCarregandoModulos(false);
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
    async function abrirFormulario() {
        setErroFormulario("");
        setFormulario(formularioInicial);
        setModalAberto(true);
        setCarregandoModulos(true);

        try {
            const resposta = await ModuloService.listarAtivos();

            setModulos(Array.isArray(resposta) ? resposta : []);
        } catch (error) {
            setErroFormulario(
                error.message || "Não foi possível carregar os módulos."
            );
        } finally {
            setCarregandoModulos(false);
        }
    }

    function fecharFormulario() {
        if (salvando) return;

        setModalAberto(false);
        setErroFormulario("");
        setFormulario(formularioInicial);
        setModoEdicao(false);
        setPlanoEditandoId(null);
    }

    function alterarCampo(event) {
        const { name, value, type, checked } = event.target;

        setFormulario(atual => ({
            ...atual,
            [name]: type === "checkbox" ? checked : value
        }));
    }

    function alterarModulo(moduloId) {
        setFormulario(atual => {
            const selecionados = atual.modulosIds.includes(moduloId)
                ? atual.modulosIds.filter(id => id !== moduloId)
                : [...atual.modulosIds, moduloId];

            return {
                ...atual,
                modulosIds: selecionados
            };
        });
    }


    
    async function salvarPlano(event) {
        event.preventDefault();

        if (salvando) return;

        const nome = formulario.nome.trim();
        const valorMensal = Number(formulario.valorMensal || 0);
        const valorAnual = Number(formulario.valorAnual || 0);
        const limiteProfissionais = Number(formulario.limiteProfissionais);
        const limiteEmpresas = Number(formulario.limiteEmpresas);
        const duracaoTrialDias = formulario.ehTrial
            ? Number(formulario.duracaoTrialDias)
            : 0;

        if (!nome) {
            setErroFormulario("Informe o nome do plano.");
            return;
        }

        if (
            valorMensal < 0 ||
            valorAnual < 0 ||
            !Number.isFinite(valorMensal) ||
            !Number.isFinite(valorAnual)
        ) {
            setErroFormulario("Os valores não podem ser negativos ou inválidos.");
            return;
        }

        if (
            !Number.isInteger(limiteProfissionais) ||
            limiteProfissionais <= 0 ||
            !Number.isInteger(limiteEmpresas) ||
            limiteEmpresas <= 0
        ) {
            setErroFormulario("Os limites devem ser números inteiros maiores que zero.");
            return;
        }

        if (formulario.ehTrial) {
            if (valorMensal !== 0 || valorAnual !== 0) {
                setErroFormulario("Planos Trial devem possuir valores iguais a zero.");
                return;
            }

            if (!Number.isInteger(duracaoTrialDias) || duracaoTrialDias <= 0) {
                setErroFormulario("Informe uma duração válida para o Trial.");
                return;
            }
        } else {
            if (valorMensal <= 0) {
                setErroFormulario("O valor mensal deve ser maior que zero.");
                return;
            }

            if (modoEdicao && valorAnual <= 0) {
                setErroFormulario(
                    "Na edição, planos comerciais devem possuir valor anual maior que zero."
                );
                return;
            }
        }

        if (formulario.modulosIds.length === 0) {
            setErroFormulario("Selecione pelo menos um módulo.");
            return;
        }

        const dados = {
            nome,
            valorMensal,
            valorAnual,
            limiteProfissionais,
            limiteEmpresas,
            ehTrial: formulario.ehTrial,
            duracaoTrialDias,
            modulosIds: formulario.modulosIds
        };

        setSalvando(true);
        setErroFormulario("");

        try {
            if (modoEdicao) {
                await PlanoService.atualizar(planoEditandoId, {
                    ...dados,
                    moduloIds: dados.modulosIds
                });
            } else {
                await PlanoService.criar(dados);
            }

            fecharFormulario();

            dispatch(ListarPlanos({
                pageNumber: 1
            }));
        } catch (error) {
            setErroFormulario(
                error.message || "Não foi possível cadastrar o plano."
            );
        } finally {
            setSalvando(false);
        }
    }
    return (
        <section className="planos-page">
            <div className="planos-header-acoes">
                <button
                    type="button"
                    className="btn-novo-plano"
                    onClick={abrirFormulario}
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
                                <td colSpan="6" className="planos-table-message">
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
            onClick={() => abrirEdicao(plano.id)}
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
                onChange={() => alternarStatusPlano(plano)}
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
            {modalAberto && (
                <div className="modal-overlay">
                    <div
                        className="modal-plano"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="modal-plano-titulo"
                    >
                        <h2 id="modal-plano-titulo">
                            {modoEdicao ? "Editar plano" : "Novo plano"}
                        </h2>

                        <form onSubmit={salvarPlano}>
                            <div className="campo-plano">
                                <label htmlFor="nome">Nome do plano</label>
                                <input
                                    id="nome"
                                    name="nome"
                                    value={formulario.nome}
                                    onChange={alterarCampo}
                                    maxLength={150}
                                    required
                                />
                            </div>

                            <div className="campos-plano-grid">
                                <div className="campo-plano">
                                    <label htmlFor="valorMensal">Valor mensal</label>
                                    <input
                                        id="valorMensal"
                                        name="valorMensal"
                                        type="number"
                                        min="0"
                                        step="0.01"
                                        value={formulario.valorMensal}
                                        onChange={alterarCampo}
                                        disabled={formulario.ehTrial}
                                    />
                                </div>

                                <div className="campo-plano">
                                    <label htmlFor="valorAnual">Valor anual</label>
                                    <input
                                        id="valorAnual"
                                        name="valorAnual"
                                        type="number"
                                        min="0"
                                        step="0.01"
                                        value={formulario.valorAnual}
                                        onChange={alterarCampo}
                                        disabled={formulario.ehTrial}
                                    />
                                </div>

                                <div className="campo-plano">
                                    <label htmlFor="limiteProfissionais">
                                        Limite de profissionais
                                    </label>
                                    <input
                                        id="limiteProfissionais"
                                        name="limiteProfissionais"
                                        type="number"
                                        min="1"
                                        step="1"
                                        value={formulario.limiteProfissionais}
                                        onChange={alterarCampo}
                                        required
                                    />
                                </div>

                                <div className="campo-plano">
                                    <label htmlFor="limiteEmpresas">
                                        Limite de empresas
                                    </label>
                                    <input
                                        id="limiteEmpresas"
                                        name="limiteEmpresas"
                                        type="number"
                                        min="1"
                                        step="1"
                                        value={formulario.limiteEmpresas}
                                        onChange={alterarCampo}
                                        required
                                    />
                                </div>
                            </div>

                            <div className="campo-plano campo-trial">
                                <label>
                                    <input
                                        type="checkbox"
                                        name="ehTrial"
                                        checked={formulario.ehTrial}
                                        onChange={event => {
                                            const marcado = event.target.checked;

                                            setFormulario(atual => ({
                                                ...atual,
                                                ehTrial: marcado,
                                                valorMensal: marcado ? "0" : "",
                                                valorAnual: marcado ? "0" : "",
                                                duracaoTrialDias: marcado ? 7 : 0
                                            }));
                                        }}
                                    />
                                    Plano Trial
                                </label>
                            </div>

                            {formulario.ehTrial && (
                                <div className="campo-plano">
                                    <label htmlFor="duracaoTrialDias">
                                        Duração do Trial (dias)
                                    </label>
                                    <input
                                        id="duracaoTrialDias"
                                        name="duracaoTrialDias"
                                        type="number"
                                        min="1"
                                        step="1"
                                        value={formulario.duracaoTrialDias}
                                        onChange={alterarCampo}
                                        required
                                    />
                                </div>
                            )}

                            <div className="campo-plano">
                                <label>Módulos disponíveis</label>

                                {carregandoModulos ? (
                                    <p>Carregando módulos...</p>
                                ) : modulos.length === 0 ? (
                                    <p>Nenhum módulo ativo encontrado.</p>
                                ) : (
                                    <div className="modulos-plano-lista">
                                        {modulos.map(modulo => (
                                            <label
                                                key={modulo.id}
                                                className="modulo-plano-item"
                                            >
                                                <input
                                                    type="checkbox"
                                                    checked={formulario.modulosIds.includes(modulo.id)}
                                                    onChange={() => alterarModulo(modulo.id)}
                                                />

                                                <span>
                                                    <strong>{modulo.nome}</strong>
                                                    {modulo.descricao && (
                                                        <small>{modulo.descricao}</small>
                                                    )}
                                                </span>
                                            </label>
                                        ))}
                                    </div>
                                )}
                            </div>

                            {erroFormulario && (
                                <div className="planos-error">
                                    {erroFormulario}
                                </div>
                            )}

                            <div className="modal-plano-acoes">
                                <button
                                    type="button"
                                    onClick={fecharFormulario}
                                    disabled={salvando}
                                >
                                    Cancelar
                                </button>

                                <button
                                    type="submit"
                                    disabled={
                                        salvando ||
                                        carregandoModulos ||
                                        modulos.length === 0
                                    }
                                >
                                    {salvando
                                        ? "Salvando..."
                                        : modoEdicao
                                            ? "Salvar alterações"
                                            : "Cadastrar plano"}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </section>
    );
}
