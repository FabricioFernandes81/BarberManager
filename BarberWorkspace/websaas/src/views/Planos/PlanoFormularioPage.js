
import React, { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import { PlanoService } from "../../services/PlanoService";
import { ModuloService } from "../../services/ModuloService";

import "../../assets/css/PlanoFormularioPage.css";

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

export function PlanoFormularioPage() {
    const navigate = useNavigate();
    const { planoId } = useParams();

    const modoEdicao = Boolean(planoId);

    const [formulario, setFormulario] = useState(formularioInicial);
    const [modulos, setModulos] = useState([]);

    const [carregando, setCarregando] = useState(true);
    const [salvando, setSalvando] = useState(false);
    const [erroFormulario, setErroFormulario] = useState("");

    useEffect(() => {
        async function carregarFormulario() {
            setCarregando(true);
            setErroFormulario("");

            try {
                if (modoEdicao) {
                    const [detalhes, listaModulos] = await Promise.all([
                        PlanoService.obterDetalhes(planoId),
                        ModuloService.listarAtivos()
                    ]);

                    setModulos(
                        Array.isArray(listaModulos) ? listaModulos : []
                    );

                    setFormulario({
                        nome: detalhes.nome || "",
                        valorMensal: String(detalhes.valorMensal ?? 0),
                        valorAnual: String(detalhes.valorAnual ?? 0),
                        limiteProfissionais: detalhes.limiteProfissionais,
                        limiteEmpresas: detalhes.limiteEmpresas,
                        ehTrial: detalhes.ehTrial,
                        duracaoTrialDias: detalhes.duracaoTrialDias,
                        modulosIds: (detalhes.modulos || []).map(
                            modulo => modulo.id
                        )
                    });
                } else {
                    const listaModulos = await ModuloService.listarAtivos();

                    setModulos(
                        Array.isArray(listaModulos) ? listaModulos : []
                    );

                    setFormulario(formularioInicial);
                }
            } catch (error) {
                setErroFormulario(
                    error.message ||
                    "Não foi possível carregar os dados do formulário."
                );
            } finally {
                setCarregando(false);
            }
        }

        carregarFormulario();
    }, [modoEdicao, planoId]);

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

    function alterarTipoPlano(event) {
        const marcado = event.target.checked;

        setFormulario(atual => ({
            ...atual,
            ehTrial: marcado,
            valorMensal: marcado ? "0" : "",
            valorAnual: marcado ? "0" : "",
            duracaoTrialDias: marcado ? 7 : 0
        }));
    }

    function validarFormulario() {
        const nome = formulario.nome.trim();

        const valorMensal = Number(formulario.valorMensal || 0);
        const valorAnual = Number(formulario.valorAnual || 0);

        const limiteProfissionais = Number(
            formulario.limiteProfissionais
        );

        const limiteEmpresas = Number(
            formulario.limiteEmpresas
        );

        const duracaoTrialDias = formulario.ehTrial
            ? Number(formulario.duracaoTrialDias)
            : 0;

        if (!nome) {
            return "Informe o nome do plano.";
        }

        if (
            valorMensal < 0 ||
            valorAnual < 0 ||
            !Number.isFinite(valorMensal) ||
            !Number.isFinite(valorAnual)
        ) {
            return "Os valores não podem ser negativos ou inválidos.";
        }

        if (
            !Number.isInteger(limiteProfissionais) ||
            limiteProfissionais <= 0 ||
            !Number.isInteger(limiteEmpresas) ||
            limiteEmpresas <= 0
        ) {
            return "Os limites devem ser números inteiros maiores que zero.";
        }

        if (formulario.ehTrial) {
            if (valorMensal !== 0 || valorAnual !== 0) {
                return "Planos Trial devem possuir valores iguais a zero.";
            }

            if (
                !Number.isInteger(duracaoTrialDias) ||
                duracaoTrialDias <= 0
            ) {
                return "Informe uma duração válida para o Trial.";
            }
        } else {
            if (valorMensal <= 0) {
                return "O valor mensal deve ser maior que zero.";
            }

            if (modoEdicao && valorAnual <= 0) {
                return "Na edição, planos comerciais devem possuir valor anual maior que zero.";
            }
        }

        if (formulario.modulosIds.length === 0) {
            return "Selecione pelo menos um módulo.";
        }

        return null;
    }

    async function salvarPlano(event) {
        event.preventDefault();

        if (salvando) return;

        const erro = validarFormulario();

        if (erro) {
            setErroFormulario(erro);
            return;
        }

        const dados = {
            nome: formulario.nome.trim(),
            valorMensal: Number(formulario.valorMensal || 0),
            valorAnual: Number(formulario.valorAnual || 0),
            limiteProfissionais: Number(formulario.limiteProfissionais),
            limiteEmpresas: Number(formulario.limiteEmpresas),
            ehTrial: formulario.ehTrial,
            duracaoTrialDias: formulario.ehTrial
                ? Number(formulario.duracaoTrialDias)
                : 0,
            modulosIds: formulario.modulosIds
        };

        setSalvando(true);
        setErroFormulario("");

        try {
            if (modoEdicao) {
                await PlanoService.atualizar(planoId, {
                    ...dados,
                    moduloIds: dados.modulosIds
                });
            } else {
                await PlanoService.criar(dados);
            }

            navigate("/planos");
        } catch (error) {
            setErroFormulario(
                error.message ||
                "Não foi possível salvar o plano."
            );
        } finally {
            setSalvando(false);
        }
    }

    function cancelar() {
        if (salvando) return;

        navigate("/planos");
    }

    if (carregando) {
        return (
            <section className="plano-form-page">
                <div className="plano-form-loading">
                    Carregando formulário...
                </div>
            </section>
        );
    }

    return (
        <section className="plano-form-page">

            <header className="plano-form-header">
                <div>
                    <button
                        type="button"
                        className="btn-voltar-planos"
                        onClick={cancelar}
                        disabled={salvando}
                    >
                        ← Voltar para planos
                    </button>

                    <h1>
                        {modoEdicao ? "Editar plano" : "Novo plano"}
                    </h1>

                    <p>
                        {modoEdicao
                            ? "Atualize as informações e os módulos do plano."
                            : "Preencha as informações para cadastrar um novo plano."}
                    </p>
                </div>
            </header>

            {erroFormulario && (
                <div className="plano-form-error" role="alert">
                    {erroFormulario}
                </div>
            )}

            <form onSubmit={salvarPlano}>

                <section className="plano-form-card">
                    <div className="plano-form-section-header">
                        <h2>Informações gerais</h2>
                        <p>Identificação e valores do plano.</p>
                    </div>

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
                            <label htmlFor="valorMensal">
                                Valor mensal
                            </label>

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
                            <label htmlFor="valorAnual">
                                Valor anual
                            </label>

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
                </section>

                <section className="plano-form-card">
                    <div className="plano-form-section-header">
                        <h2>Configuração do Trial</h2>
                        <p>Defina se o plano será disponibilizado como avaliação gratuita.</p>
                    </div>

                    <div className="campo-trial">
                        <label>
                            <input
                                type="checkbox"
                                name="ehTrial"
                                checked={formulario.ehTrial}
                                onChange={alterarTipoPlano}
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
                </section>

                <section className="plano-form-card">
                    <div className="plano-form-section-header">
                        <h2>Módulos do plano</h2>
                        <p>Selecione os módulos que estarão disponíveis neste plano.</p>
                    </div>

                    {modulos.length === 0 ? (
                        <p className="plano-form-empty">
                            Nenhum módulo ativo encontrado.
                        </p>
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
                </section>

                <footer className="plano-form-actions">
                    <button
                        type="button"
                        className="btn-cancelar-plano"
                        onClick={cancelar}
                        disabled={salvando}
                    >
                        Cancelar
                    </button>

                    <button
                        type="submit"
                        className="btn-salvar-plano"
                        disabled={salvando || modulos.length === 0}
                    >
                        {salvando
                            ? "Salvando..."
                            : modoEdicao
                                ? "Salvar alterações"
                                : "Cadastrar plano"}
                    </button>
                </footer>

            </form>
        </section>
    );
}
