
import { apiAdminRequest } from "../api/ApiAdmin";

const BASE_URL = "/api/WhatsApp/instancia";
const VERIFICACAO_URL = "/api/notificacoes/whatsapp/verificacao";

export async function obterConfiguracaoWhatsApp() {
    return apiAdminRequest(BASE_URL);
}

export async function criarInstanciaWhatsApp() {
    return apiAdminRequest(BASE_URL, {
        method: "POST"
    });
}

export async function iniciarVerificacaoWhatsApp(telefoneE164) {
    return apiAdminRequest(VERIFICACAO_URL, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ telefoneE164 })
    });
}

export async function confirmarVerificacaoWhatsApp(
    desafioId,
    codigo
) {
    return apiAdminRequest(
        `${VERIFICACAO_URL}/${desafioId}/confirmar`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ codigo })
        }
    );
}

export async function atualizarConfiguracaoWhatsApp(
    numeroWhatsApp,
    ativo
) {
    return apiAdminRequest(BASE_URL, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            numeroWhatsApp,
            ativo
        })
    });
}

const WhatsAppService = {
    obterConfiguracaoWhatsApp,
    criarInstanciaWhatsApp,
    iniciarVerificacaoWhatsApp,
    confirmarVerificacaoWhatsApp,
    atualizarConfiguracaoWhatsApp
};

export default WhatsAppService;
