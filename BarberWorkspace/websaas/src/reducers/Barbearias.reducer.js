
import { TypeBarbearias } from "../action/Type/typeBarbearias";

const initialState = {
    barbearias: [],
    loading: false,
    error: null,

    filtros: {
        searchTerm: "",
        status: ""
    },

    paginacao: {
        pageNumber: 1,
        pageSize: 10,
        totalPages: 0,
        totalRecords: 0
    },

    alteracaoAcesso: {
        loading: false,
        empresaId: null,
        error: null,
        mensagem: null
    },

    detalhes: {
        empresa: null,
        loading: false,
        error: null
    }
};

export const BarbeariasReducer = (state = initialState, action) => {
    switch (action.type) {
        case TypeBarbearias.LISTAR_REQUEST:
            return {
                ...state,
                loading: true,
                error: null,
                filtros: {
                    ...state.filtros,
                    searchTerm: action.payload.searchTerm,
                    status: action.payload.status
                },
                paginacao: {
                    ...state.paginacao,
                    pageNumber: action.payload.pageNumber,
                    pageSize: action.payload.pageSize
                }
            };

        case TypeBarbearias.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                error: null,
                barbearias: response?.data ?? [],
                paginacao: {
                    ...state.paginacao,
                    pageNumber: response?.pageNumber ??
                        state.paginacao.pageNumber,
                    pageSize: response?.pageSize ??
                        state.paginacao.pageSize,
                    totalPages: response?.totalPages ?? 0,
                    totalRecords: response?.totalRecords ?? 0
                }
            };
        }

        case TypeBarbearias.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeBarbearias.ATUALIZAR_FILTRO:
            return {
                ...state,
                filtros: {
                    ...state.filtros,
                    [action.payload.field]: action.payload.value
                }
            };

        case TypeBarbearias.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };

        case TypeBarbearias.ALTERAR_ACESSO_REQUEST:
            return {
                ...state,
                alteracaoAcesso: {
                    loading: true,
                    empresaId: action.payload.empresaId,
                    error: null,
                    mensagem: null
                }
            };

        case TypeBarbearias.ALTERAR_ACESSO_SUCCESS: {
            const { empresaId, habilitarAcesso, mensagem } = action.payload;

            return {
                ...state,
                barbearias: state.barbearias.map(empresa =>
                    String(empresa.id) === String(empresaId)
                        ? {
                            ...empresa,
                            status: habilitarAcesso ? "Ativo" : "Suspenso"
                        }
                        : empresa
                ),
                alteracaoAcesso: {
                    loading: false,
                    empresaId: null,
                    error: null,
                    mensagem
                }
            };
        }

        case TypeBarbearias.ALTERAR_ACESSO_FAILURE:
            return {
                ...state,
                alteracaoAcesso: {
                    loading: false,
                    empresaId: null,
                    error: action.payload,
                    mensagem: null
                }
            };

        case TypeBarbearias.LIMPAR_RESULTADO_ACESSO:
            return {
                ...state,
                alteracaoAcesso: {
                    ...state.alteracaoAcesso,
                    error: null,
                    mensagem: null
                }
            };

            case TypeBarbearias.DETALHES_REQUEST:
    return {
        ...state,
        detalhes: {
            empresa: null,
            loading: true,
            error: null
        }
    };

case TypeBarbearias.DETALHES_SUCCESS:
    return {
        ...state,
        detalhes: {
            empresa: action.payload,
            loading: false,
            error: null
        }
    };

case TypeBarbearias.DETALHES_FAILURE:
    return {
        ...state,
        detalhes: {
            empresa: null,
            loading: false,
            error: action.payload
        }
    };

case TypeBarbearias.LIMPAR_DETALHES:
    return {
        ...state,
        detalhes: {
            empresa: null,
            loading: false,
            error: null
        }
    };
        default:
            return state;
    }
};
