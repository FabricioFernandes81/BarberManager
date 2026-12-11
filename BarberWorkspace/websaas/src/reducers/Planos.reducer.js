
import { TypePlanos } from "../action/Type/typePlanos";

const initialState = {
    planos: [],
    loading: false,
    error: null,

    filtros: {
        searchTerm: "",
        status: "",
        sortBy: ""
    },

    paginacao: {
        pageNumber: 1,
        pageSize: 10,
        totalPages: 0,
        totalRecords: 0
    }
};

export const PlanosReducer = (state = initialState, action) => {
    switch (action.type) {

        case TypePlanos.LISTAR_REQUEST:
            return {
                ...state,
                loading: true,
                error: null,

                filtros: {
                    ...state.filtros,
                    searchTerm: action.payload.searchTerm,
                    status: action.payload.status,
                    sortBy: action.payload.sortBy
                },

                paginacao: {
                    ...state.paginacao,
                    pageNumber: action.payload.pageNumber,
                    pageSize: action.payload.pageSize
                }
            };

        case TypePlanos.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                error: null,
                planos: response?.data ?? [],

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

        case TypePlanos.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypePlanos.ATUALIZAR_FILTRO:
            return {
                ...state,
                filtros: {
                    ...state.filtros,
                    [action.payload.field]: action.payload.value
                }
            };

        case TypePlanos.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };

        default:
            return state;
    }
};
