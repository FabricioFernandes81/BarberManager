import { TypeUsuariosSaas } from "../action/Type/typeUsuariosSaas";

const initialState = {
    usuarios: [],
    loading: false,
    error: null,

    filtros: {
        searchTerm: ""
    },

    paginacao: {
        pageNumber: 1,
        pageSize: 10,
        totalPages: 0,
        totalRecords: 0
    }
};

export const UsuariosSaasReducer = (
    state = initialState,
    action
) => {
    switch (action.type) {
        case TypeUsuariosSaas.LISTAR_REQUEST:
            return {
                ...state,
                loading: true,
                error: null,
                filtros: {
                    ...state.filtros,
                    searchTerm: action.payload.searchTerm
                },
                paginacao: {
                    ...state.paginacao,
                    pageNumber: action.payload.pageNumber,
                    pageSize: action.payload.pageSize
                }
            };

        case TypeUsuariosSaas.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                error: null,
                usuarios: response?.data ?? [],
                paginacao: {
                    pageNumber: response?.pageNumber ?? 1,
                    pageSize: response?.pageSize ?? 10,
                    totalPages: response?.totalPages ?? 0,
                    totalRecords: response?.totalRecords ?? 0
                }
            };
        }

        case TypeUsuariosSaas.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeUsuariosSaas.ATUALIZAR_FILTRO:
            return {
                ...state,
                filtros: {
                    ...state.filtros,
                    [action.payload.field]: action.payload.value
                }
            };

        case TypeUsuariosSaas.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };

        default:
            return state;
    }
};