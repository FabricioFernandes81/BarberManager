
import { TypeAdministradoresBarbearias } from "../action/Type/typeAdministradoresBarbearias";

const initialState = {
    administradores: [],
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

export const AdministradoresBarbeariasReducer = (
    state = initialState,
    action
) => {
    switch (action.type) {
        case TypeAdministradoresBarbearias.LISTAR_REQUEST:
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

        case TypeAdministradoresBarbearias.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                error: null,
                administradores: response?.data ?? [],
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

        case TypeAdministradoresBarbearias.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeAdministradoresBarbearias.ATUALIZAR_FILTRO:
            return {
                ...state,
                filtros: {
                    ...state.filtros,
                    [action.payload.field]: action.payload.value
                }
            };

        case TypeAdministradoresBarbearias.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };

        default:
            return state;
    }
};
