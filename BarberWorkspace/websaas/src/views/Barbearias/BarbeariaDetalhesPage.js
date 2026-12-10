
import React, { useEffect } from "react";
import { useDispatch, useSelector } from "react-redux";
import { useNavigate, useParams } from "react-router-dom";

import {
    ObterDetalhesBarbearia,
    LimparDetalhesBarbearia
} from "../../action/action.Barbearias";

import "../../assets/css/BarbeariaDetalhesPage.css";

function valorOuTraco(valor) {
    return valor === null || valor === undefined || valor === ""
        ? "-"
        : valor;
}

function formatarData(valor) {
    if (!valor) return "-";

    const data = String(valor).substring(0, 10);
    const partes = data.split("-");

    if (partes.length !== 3) return valor;

    return `${partes[2]}/${partes[1]}/${partes[0]}`;
}

function formatarMoeda(valor) {
    if (valor === null || valor === undefined) return "-";

    return Number(valor).toLocaleString("pt-BR", {
        style: "currency",
        currency: "BRL"
    });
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

function CampoDetalhe({ titulo, valor }) {
    return (
        <div className="detalhe-campo">
            <span>{titulo}</span>
            <strong>{valorOuTraco(valor)}</strong>
        </div>
    );
}

export function BarbeariaDetalhesPage() {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    const { empresaId } = useParams();

const {
    empresa,
    loading,
    error
} = useSelector(state => ({
    empresa: state.Barbearias?.detalhes?.empresa ?? null,
    loading: state.Barbearias?.detalhes?.loading ?? false,
    error: state.Barbearias?.detalhes?.error ?? null
}));

    useEffect(() => {
        dispatch(ObterDetalhesBarbearia(empresaId));

        return () => {
            dispatch(LimparDetalhesBarbearia());
        };
    }, [dispatch, empresaId]);

    if (loading) {
        return (
            <section className="barbearia-detalhes-page">
                <div className="detalhes-mensagem">
                    Carregando detalhes da barbearia...
                </div>
            </section>
        );
    }

    if (error) {
        return (
            <section className="barbearia-detalhes-page">
                <button
                    type="button"
                    className="btn-voltar-detalhes"
                    onClick={() => navigate("/barbearias")}
                >
                    Voltar para barbearias
                </button>

                <div className="detalhes-erro">
                    {error}
                </div>
            </section>
        );
    }

    if (!empresa) {
        return (
            <section className="barbearia-detalhes-page">
                <button
                    type="button"
                    className="btn-voltar-detalhes"
                    onClick={() => navigate("/barbearias")}
                >
                    Voltar para barbearias
                </button>

                <div className="detalhes-mensagem">
                    Nenhum detalhe de barbearia disponível.
                </div>
            </section>
        );
    }

    const responsavel = empresa.responsavel;
    const assinatura = empresa.assinatura;

    return (
        <section className="barbearia-detalhes-page">

            <header className="detalhes-header">
                <div>
                    <button
                        type="button"
                        className="btn-voltar-detalhes"
                        onClick={() => navigate("/barbearias")}
                    >
                        ← Voltar
                    </button>

                    <h1>Detalhes da barbearia</h1>

                    <p>
                        Informações cadastrais, responsável e assinatura.
                    </p>
                </div>
            </header>

            <section className="detalhes-card">
                <div className="detalhes-card-header">
                    <h2>Dados da empresa</h2>

                    <span className="detalhes-status">
                        {valorOuTraco(empresa.status)}
                    </span>
                </div>

                <div className="detalhes-grid">
                    <CampoDetalhe
                        titulo="Razão social"
                        valor={empresa.razaoSocial}
                    />

                    <CampoDetalhe
                        titulo="Nome fantasia"
                        valor={empresa.nomeFantasia}
                    />

                    <CampoDetalhe
                        titulo="CNPJ"
                        valor={formatarCnpj(empresa.cnpj)}
                    />

                    <CampoDetalhe
                        titulo="E-mail"
                        valor={empresa.email}
                    />

                    <CampoDetalhe
                        titulo="Telefone"
                        valor={empresa.telefone}
                    />

                    <CampoDetalhe
                        titulo="Identificador"
                        valor={empresa.id}
                    />

                    <CampoDetalhe
                        titulo="Data do bloqueio"
                        valor={formatarData(empresa.dataBloqueio)}
                    />

                    <CampoDetalhe
                        titulo="Motivo do bloqueio"
                        valor={empresa.motivoBloqueio}
                    />
                </div>
            </section>

            <section className="detalhes-card">
                <div className="detalhes-card-header">
                    <h2>Responsável</h2>
                </div>

                {responsavel ? (
                    <div className="detalhes-grid">
                        <CampoDetalhe
                            titulo="Nome"
                            valor={responsavel.nome}
                        />

                        <CampoDetalhe
                            titulo="E-mail"
                            valor={responsavel.email}
                        />

                        <CampoDetalhe
                            titulo="Telefone"
                            valor={responsavel.telefone}
                        />

                        <CampoDetalhe
                            titulo="CPF"
                            valor={responsavel.cpf}
                        />
                    </div>
                ) : (
                    <p className="detalhes-vazio">
                        Não há responsável vinculado.
                    </p>
                )}
            </section>

            <section className="detalhes-card">
                <div className="detalhes-card-header">
                    <h2>Assinatura</h2>
                </div>

                {assinatura ? (
                    <>
                        <div className="detalhes-grid">
                            <CampoDetalhe
                                titulo="Plano"
                                valor={assinatura.plano}
                            />

                            <CampoDetalhe
                                titulo="Status"
                                valor={assinatura.status}
                            />

                            <CampoDetalhe
                                titulo="Valor"
                                valor={formatarMoeda(assinatura.valor)}
                            />

                            <CampoDetalhe
                                titulo="Periodicidade"
                                valor={assinatura.periodicidadeCobranca}
                            />

                            <CampoDetalhe
                                titulo="Data de início"
                                valor={formatarData(assinatura.dataInicio)}
                            />

                            <CampoDetalhe
                                titulo="Data de vencimento"
                                valor={formatarData(assinatura.dataVencimento)}
                            />

                            <CampoDetalhe
                                titulo="Último pagamento"
                                valor={formatarData(
                                    assinatura.dataUltimoPagamento
                                )}
                            />

                            <CampoDetalhe
                                titulo="Data de cancelamento"
                                valor={formatarData(
                                    assinatura.dataCancelamento
                                )}
                            />

                            <CampoDetalhe
                                titulo="Renovação automática"
                                valor={
                                    assinatura.renovacaoAutomatica
                                        ? "Sim"
                                        : "Não"
                                }
                            />

                            <CampoDetalhe
                                titulo="Trial"
                                valor={assinatura.trial ? "Sim" : "Não"}
                            />

                            <CampoDetalhe
                                titulo="Fim do trial"
                                valor={formatarData(assinatura.dataFimTrial)}
                            />
                        </div>
                    </>
                ) : (
                    <p className="detalhes-vazio">
                        Não há assinatura vinculada.
                    </p>
                )}
            </section>

        </section>
    );
}
