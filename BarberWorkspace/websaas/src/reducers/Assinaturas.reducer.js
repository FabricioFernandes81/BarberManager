
import { TypeAssinaturas } from "../action/Type/typeAssinaturas";

const initialState = {
    assinaturas: [],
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

export const AssinaturasReducer = (state = initialState, action) => {
    switch (action.type) {
        case TypeAssinaturas.LISTAR_REQUEST:
            return {
                ...state,
                loading: true,
                error: null
            };

        case TypeAssinaturas.LISTAR_SUCCESS: {
            const response = action.payload;

            return {
                ...state,
                loading: false,
                assinaturas: response?.data ?? [],
                paginacao: {
                    pageNumber: response?.pageNumber ?? 1,
                    pageSize: response?.pageSize ?? 10,
                    totalPages: response?.totalPages ?? 0,
                    totalRecords: response?.totalRecords ?? 0
                }
            };
        }

        case TypeAssinaturas.LISTAR_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeAssinaturas.ATUALIZAR_FILTRO:
            return {
                ...state,
                filtros: {
                    ...state.filtros,
                    [action.payload.field]: action.payload.value
                }
            };

        case TypeAssinaturas.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };

        default:
            return state;
    }
};
