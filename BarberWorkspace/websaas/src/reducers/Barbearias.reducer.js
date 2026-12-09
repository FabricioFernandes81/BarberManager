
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
    }
};

export const BarbeariasReducer = (
    state = initialState,
    action
) => {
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
                    pageNumber:
                        response?.pageNumber ??
                        state.paginacao.pageNumber,

                    pageSize:
                        response?.pageSize ??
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

        default:
            return state;
    }
};
