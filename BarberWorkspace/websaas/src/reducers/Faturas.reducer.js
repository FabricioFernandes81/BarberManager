
import { TypeFaturas } from "../action/Type/typeFaturas";

const initialState = {
    faturas: [],
    detalhes: null,

    loading: false,
    loadingDetalhes: false,

    error: null,
    errorDetalhes: null,

    assinaturaId: null,

    paginacao: {
        pageNumber: 1,
        pageSize: 10,
        totalPages: 0,
        totalRecords: 0
    },
    statusPagamento: null,
    tentativasPagamento: [],
    loadingStatusPagamento: false,
    loadingTentativasPagamento: false,
    errorPagamento: null,

    faturasGlobais: [],
loadingGlobais: false,
errorGlobais: null,

filtrosGlobais: {
    searchTerm: "",
    status: ""
},

faturasGlobaisPaginacao: {
    pageNumber: 1,
    pageSize: 10,
    totalPages: 0,
    totalRecords: 0
},
};

export const FaturasReducer = (
    state = initialState,
    action
) => {
    switch (action.type) {
        case TypeFaturas.LISTAR_REQUEST:
            return {
                ...state,
                loading: true,
                error: null,
                assinaturaId: action.payload.assinaturaId
            };

        case TypeFaturas.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                faturas: response?.data ?? [],
                paginacao: {
                    pageNumber: response?.pageNumber ?? 1,
                    pageSize: response?.pageSize ?? 10,
                    totalPages: response?.totalPages ?? 0,
                    totalRecords: response?.totalRecords ?? 0
                }
            };
        }

        case TypeFaturas.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeFaturas.DETALHES_REQUEST:
            return {
                ...state,
                loadingDetalhes: true,
                errorDetalhes: null,
                detalhes: null
            };

        case TypeFaturas.DETALHES_SUCCESS:
            return {
                ...state,
                loadingDetalhes: false,
                detalhes: action.payload
            };

        case TypeFaturas.DETALHES_FAILURE:
            return {
                ...state,
                loadingDetalhes: false,
                errorDetalhes: action.payload
            };

        case TypeFaturas.LIMPAR_ERRO:
            return {
                ...state,
                error: null,
                errorDetalhes: null
            };

        case TypeFaturas.LIMPAR_DETALHES:
            return {
                ...state,
                detalhes: null,
                errorDetalhes: null,
                loadingDetalhes: false
            };
        

case TypeFaturas.OBTER_STATUS_REQUEST:
    return {
        ...state,
        loadingStatusPagamento: true,
        errorPagamento: null
    };

case TypeFaturas.OBTER_STATUS_SUCCESS:
    return {
        ...state,
        loadingStatusPagamento: false,
        statusPagamento: action.payload
    };

case TypeFaturas.OBTER_STATUS_FAILURE:
    return {
        ...state,
        loadingStatusPagamento: false,
        errorPagamento: action.payload
    };

case TypeFaturas.LISTAR_TENTATIVAS_REQUEST:
    return {
        ...state,
        loadingTentativasPagamento: true,
        errorPagamento: null
    };

case TypeFaturas.LISTAR_TENTATIVAS_SUCCESS:
    return {
        ...state,
        loadingTentativasPagamento: false,
        tentativasPagamento: action.payload ?? []
    };

case TypeFaturas.LISTAR_TENTATIVAS_FAILURE:
    return {
        ...state,
        loadingTentativasPagamento: false,
        errorPagamento: action.payload
    };

case TypeFaturas.LIMPAR_PAGAMENTO:
    return {
        ...state,
        statusPagamento: null,
        tentativasPagamento: [],
        loadingStatusPagamento: false,
        loadingTentativasPagamento: false,
        errorPagamento: null
    };

    case TypeFaturas.GLOBAL_LISTAR_REQUEST:
    return {
        ...state,
        loadingGlobais: true,
        errorGlobais: null,
        filtrosGlobais: {
            searchTerm: action.payload.searchTerm,
            status: action.payload.status
        }
    };

case TypeFaturas.GLOBAL_LISTAR_SUCCESS: {
    const response = action.payload;

    return {
        ...state,
        loadingGlobais: false,
        faturasGlobais: response?.data ?? [],
        faturasGlobaisPaginacao: {
            pageNumber: response?.pageNumber ?? 1,
            pageSize: response?.pageSize ?? 10,
            totalPages: response?.totalPages ?? 0,
            totalRecords: response?.totalRecords ?? 0
        }
    };
}

case TypeFaturas.GLOBAL_LISTAR_FAILURE:
    return {
        ...state,
        loadingGlobais: false,
        errorGlobais: action.payload
    };
  

        default:
            return state;
    }
};
