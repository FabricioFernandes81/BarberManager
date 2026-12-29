
import { apiClienteRequest } from "../api/ApiCliente";

const BASE_URL = "/api/publico/barbearias";

const BarbeariaPublicaService = {
    async obterPorSlug(slug) {
        if (!slug?.trim()) {
            throw new Error("Slug da barbearia não informado.");
        }

        return apiClienteRequest(
            `${BASE_URL}/${encodeURIComponent(slug.trim())}`,
            {
                method: "GET"
            }
        );
    },

    async listarServicos(slug) {
        if (!slug?.trim()) {
            throw new Error("Slug da barbearia não informado.");
        }

        return apiClienteRequest(
            `${BASE_URL}/${encodeURIComponent(slug.trim())}/servicos`,
            {
                method: "GET"
            }
        );
    },
async listarProfissionais(slug, servicoId) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!servicoId) {
        throw new Error("Serviço não informado.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/servicos/${servicoId}/profissionais`,
        {
            method: "GET"
        }
    );
},
async listarDisponibilidade(
    slug,
    servicoId,
    profissionalId,
    data,
    signal
) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!servicoId || !profissionalId) {
        throw new Error("Serviço e profissional devem ser informados.");
    }

    if (!data) {
        throw new Error("Data para consulta não informada.");
    }

    const url =
        `${BASE_URL}/${encodeURIComponent(slug.trim())}` +
        `/servicos/${servicoId}` +
        `/profissionais/${profissionalId}` +
        `/disponibilidade?data=${encodeURIComponent(data)}`;

    return apiClienteRequest(url, {
        method: "GET",
        signal,
        skipAuth: true
    });
},async solicitarVerificacaoCadastro(slug, telefone) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!telefone?.trim()) {
        throw new Error("Telefone não informado.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/cadastro/verificacao`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                telefone
            }),
            skipAuth: true
        }
    );
},
async confirmarVerificacaoCadastro(slug, desafioId, codigo) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!desafioId) {
        throw new Error("Desafio de verificação não informado.");
    }

    if (!/^\d{6}$/.test(codigo)) {
        throw new Error("Informe o código de seis dígitos.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/cadastro/verificacao/confirmar`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                desafioId,
                codigo
            }),
            skipAuth: true
        }
    );
},

async cadastrarClientePublico(slug, dados) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!dados?.tokenAutorizacaoPublica) {
        throw new Error("Autorização de cadastro não informada.");
    }

    if (!dados.servicoId || !dados.profissionalId) {
        throw new Error("Serviço e profissional são obrigatórios.");
    }

    if (!dados.dataHoraInicio) {
        throw new Error("Horário do agendamento não informado.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/cadastro`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                nomeCompleto: dados.nomeCompleto,
                telefone: dados.telefone,
                cpf: dados.cpf,
                email: dados.email,
                tokenAutorizacaoPublica:
                    dados.tokenAutorizacaoPublica,
                servicoId: dados.servicoId,
                profissionalId: dados.profissionalId,
                dataHoraInicio: dados.dataHoraInicio
            }),
            skipAuth: true
        }
    );
},
async criarAgendamentoPublico(slug, dados) {
    if (!slug?.trim()) {
        throw new Error("Slug da barbearia não informado.");
    }

    if (!dados?.tokenAutorizacaoAgendamento) {
        throw new Error("Autorização de agendamento não informada.");
    }

    return apiClienteRequest(
        `${BASE_URL}/${encodeURIComponent(slug.trim())}/agendamentos`,
        {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                tokenAutorizacaoAgendamento:
                    dados.tokenAutorizacaoAgendamento,
                observacoes: dados.observacoes ?? null
            }),
            skipAuth: true
        }
    );
},





};

export default BarbeariaPublicaService;
