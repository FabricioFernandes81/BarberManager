
import { useEffect, useState } from "react";

import WhatsAppService from "../../../services/admin/WhatsAppService";
import "./WhatsAppPage.css";

function WhatsAppPage() {
    const [configuracao, setConfiguracao] = useState(null);
    const [precisaProvisionar, setPrecisaProvisionar] = useState(false);

    const [qrCode, setQrCode] = useState(null);
    const [telefone, setTelefone] = useState("");
    const [codigo, setCodigo] = useState("");
    const [desafioId, setDesafioId] = useState(null);

    const [verificado, setVerificado] = useState(false);
    const [ativo, setAtivo] = useState(true);

    const [carregando, setCarregando] = useState(true);
    const [processando, setProcessando] = useState(false);
    const [mensagem, setMensagem] = useState("");
    const [erro, setErro] = useState("");

    const status = configuracao?.statusConexao;

    const conectado = status === 3 || status === "Conectado";

    async function carregarConfiguracao() {
        setCarregando(true);
        setErro("");
        setMensagem("");

        try {
            const resultado =
                await WhatsAppService.obterConfiguracaoWhatsApp();

            setConfiguracao(resultado);
            setTelefone(resultado.numeroWhatsApp || "");
            setAtivo(resultado.ativo ?? true);
            setVerificado(
                resultado.numeroWhatsAppVerificado ?? false
            );

            setPrecisaProvisionar(false);
        } catch (e) {
            const texto = (e.message || "").toLowerCase();

            if (texto.includes("configuração whatsapp não encontrada")) {
                setPrecisaProvisionar(true);
                setConfiguracao(null);
            } else {
                setErro(e.message || "Não foi possível consultar a configuração.");
            }
        } finally {
            setCarregando(false);
        }
    }

    useEffect(() => {
        carregarConfiguracao();
    }, []);

    async function provisionarInstancia() {
        setProcessando(true);
        setErro("");
        setMensagem("");

        try {
            const resultado =
                await WhatsAppService.criarInstanciaWhatsApp();

            setQrCode(resultado.qrCodeBase64 || null);
            setMensagem(
                "Instância criada. Leia o QR Code com o WhatsApp da barbearia."
            );

            setPrecisaProvisionar(false);
        } catch (e) {
            setErro(e.message || "Não foi possível criar a instância.");
        } finally {
            setProcessando(false);
        }
    }

    function obterTelefoneE164() {
        const digitos = telefone.replace(/\D/g, "");

        if (digitos.length < 8 || digitos.length > 15) {
            throw new Error(
                "Informe um telefone válido com código do país e DDD."
            );
        }

        return `+${digitos}`;
    }

    async function solicitarCodigo() {
        setProcessando(true);
        setErro("");
        setMensagem("");
        setCodigo("");
        setDesafioId(null);
        setVerificado(false);

        try {
            if (!conectado) {
                throw new Error(
                    "Conecte a instância WhatsApp antes de solicitar o código."
                );
            }

            const telefoneE164 = obterTelefoneE164();

            const resultado =
                await WhatsAppService.iniciarVerificacaoWhatsApp(
                    telefoneE164
                );

            setDesafioId(resultado.desafioId);

            setMensagem(
                "Solicitação registrada. O código será enviado pelo WhatsApp da plataforma."
            );
        } catch (e) {
            setErro(e.message || "Não foi possível solicitar o código.");
        } finally {
            setProcessando(false);
        }
    }

    async function confirmarCodigo() {
        if (!desafioId) {
            setErro("Solicite primeiro um código de verificação.");
            return;
        }

        if (!/^\d{6}$/.test(codigo)) {
            setErro("Informe o código numérico de seis dígitos.");
            return;
        }

        setProcessando(true);
        setErro("");
        setMensagem("");

        try {
            const resultado =
                await WhatsAppService.confirmarVerificacaoWhatsApp(
                    desafioId,
                    codigo
                );

            if (!resultado.confirmado) {
                throw new Error(
                    `Código não confirmado. Tentativas restantes: ${
                        resultado.tentativasRestantes ?? 0
                    }.`
                );
            }

            setVerificado(true);
            setMensagem(
                "Número confirmado com sucesso. Agora você pode salvar a configuração."
            );
        } catch (e) {
            setErro(e.message || "Não foi possível confirmar o código.");
        } finally {
            setProcessando(false);
        }
    }

    async function salvarConfiguracao() {
        setProcessando(true);
        setErro("");
        setMensagem("");

        try {
            if (!verificado) {
                throw new Error(
                    "É necessário confirmar o número antes de salvar."
                );
            }

            const telefoneE164 = obterTelefoneE164();

            const resultado =
                await WhatsAppService.atualizarConfiguracaoWhatsApp(
                    telefoneE164,
                    ativo
                );

            setConfiguracao(resultado);
            setVerificado(resultado.numeroWhatsAppVerificado ?? true);

            setMensagem("Configuração WhatsApp salva com sucesso.");
            setDesafioId(null);
            setCodigo("");
        } catch (e) {
            setErro(e.message || "Não foi possível salvar a configuração.");
        } finally {
            setProcessando(false);
        }
    }

    if (carregando) {
        return (
            <div className="whatsapp-page">
                Carregando configuração WhatsApp...
            </div>
        );
    }

    return (
        <div className="whatsapp-page">
            <div className="whatsapp-page-header">
                <div>
                    <h1>Integração WhatsApp</h1>
                    <p>
                        Configure e valide o número utilizado
                        nas notificações da barbearia.
                    </p>
                </div>

                <button
                    type="button"
                    className="whatsapp-button secondary"
                    onClick={carregarConfiguracao}
                    disabled={processando}
                >
                    Atualizar situação
                </button>
            </div>

            {erro && (
                <div className="whatsapp-alert error">
                    {erro}
                </div>
            )}

            {mensagem && (
                <div className="whatsapp-alert success">
                    {mensagem}
                </div>
            )}

            <section className="whatsapp-card">
                <h2>1. Conexão da instância</h2>

                {precisaProvisionar ? (
                    <>
                        <p>
                            Esta empresa ainda não possui uma instância
                            WhatsApp provisionada.
                        </p>

                        <button
                            type="button"
                            className="whatsapp-button primary"
                            onClick={provisionarInstancia}
                            disabled={processando}
                        >
                            {processando
                                ? "Provisionando..."
                                : "Criar instância WhatsApp"}
                        </button>
                    </>
                ) : (
                    <>
                        <div className="whatsapp-status">
                            <strong>Estado da conexão:</strong>
                            <span>
                                {status === 1 || status === "Provisionando"
                                    ? "Provisionando"
                                    : status === 2 || status === "AguardandoConexao"
                                        ? "Aguardando conexão"
                                        : conectado
                                            ? "Conectado"
                                            : status === 4 || status === "Desconectado"
                                                ? "Desconectado"
                                                : status === 5 || status === "FalhaProvisionamento"
                                                    ? "Falha no provisionamento"
                                                    : "Não identificado"}
                            </span>
                        </div>

                        {conectado && (
                            <p className="whatsapp-connected">
                                Instância conectada à plataforma.
                            </p>
                        )}

                        {!conectado && !qrCode && (
                            <p>
                                A instância já existe, mas a consulta atual
                                não disponibiliza seu QR Code. Não tente
                                criar outra instância. Será necessário
                                recuperar o QR Code pela API.
                            </p>
                        )}
                    </>
                )}

                {qrCode && (
                    <div className="whatsapp-qrcode">
                        <p>
                            Escaneie o QR Code pelo aplicativo WhatsApp:
                            Dispositivos conectados, Conectar dispositivo.
                        </p>

                        <img
                            src={
                                qrCode.startsWith("data:image")
                                    ? qrCode
                                    : `data:image/png;base64,${qrCode}`
                            }
                            alt="QR Code para conectar o WhatsApp"
                        />
                    </div>
                )}
            </section>

            <section className="whatsapp-card">
                <h2>2. Verificação do número</h2>

                <label htmlFor="telefoneWhatsApp">
                    Número WhatsApp com código do país e DDD
                </label>

                <input
                    id="telefoneWhatsApp"
                    type="tel"
                    placeholder="+5551999999999"
                    value={telefone}
                    onChange={(e) => {
                        setTelefone(e.target.value);
                        setVerificado(false);
                        setDesafioId(null);
                        setCodigo("");
                    }}
                    disabled={processando}
                />

                <button
                    type="button"
                    className="whatsapp-button primary"
                    onClick={solicitarCodigo}
                    disabled={processando || !conectado}
                >
                    Solicitar código pelo WhatsApp
                </button>

                {!conectado && (
                    <small>
                        A instância precisa estar conectada para enviar
                        o código de verificação.
                    </small>
                )}

                {desafioId && (
                    <div className="whatsapp-code-area">
                        <label htmlFor="codigoWhatsApp">
                            Código recebido no WhatsApp
                        </label>

                        <input
                            id="codigoWhatsApp"
                            type="text"
                            inputMode="numeric"
                            maxLength={6}
                            placeholder="000000"
                            value={codigo}
                            onChange={(e) =>
                                setCodigo(
                                    e.target.value.replace(/\D/g, "")
                                )
                            }
                            disabled={processando}
                        />

                        <button
                            type="button"
                            className="whatsapp-button secondary"
                            onClick={confirmarCodigo}
                            disabled={processando}
                        >
                            Confirmar código
                        </button>
                    </div>
                )}

                {verificado && (
                    <p className="whatsapp-connected">
                        Número verificado.
                    </p>
                )}
            </section>

            <section className="whatsapp-card">
                <h2>3. Salvar configuração</h2>

                <label className="whatsapp-checkbox">
                    <input
                        type="checkbox"
                        checked={ativo}
                        onChange={(e) => setAtivo(e.target.checked)}
                        disabled={processando}
                    />
                    Ativar notificações WhatsApp
                </label>

                <button
                    type="button"
                    className="whatsapp-button primary"
                    onClick={salvarConfiguracao}
                    disabled={processando || !verificado}
                >
                    Salvar configuração
                </button>

                {!verificado && (
                    <small>
                        O salvamento será liberado após a confirmação
                        do código enviado pelo n8n.
                    </small>
                )}
            </section>
        </div>
    );
}

export default WhatsAppPage;
