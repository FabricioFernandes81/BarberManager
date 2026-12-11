
import { TypeDashboard } from "../action/Type/typeDashboard";

const initialState = {
    resumo: null,
    historico: null,
    loading: false,
    loadingHistorico: false,
    error: null,
    errorHistorico: null
};

export const DashboardReducer = (
    state = initialState,
    action
) => {
    switch (action.type) {
        case TypeDashboard.RESUMO_REQUEST:
            return {
                ...state,
                loading: true,
                error: null
            };

        case TypeDashboard.RESUMO_SUCCESS:
            return {
                ...state,
                loading: false,
                resumo: action.payload
            };

        case TypeDashboard.RESUMO_FAILURE:
            return {
                ...state,
                loading: false,
                error: action.payload
            };

        case TypeDashboard.LIMPAR_ERRO:
            return {
                ...state,
                error: null
            };


case TypeDashboard.HISTORICO_REQUEST:
    return {
        ...state,
        loadingHistorico: true,
        errorHistorico: null
    };

case TypeDashboard.HISTORICO_SUCCESS:
    return {
        ...state,
        loadingHistorico: false,
        historico: action.payload
    };

case TypeDashboard.HISTORICO_FAILURE:
    return {
        ...state,
        loadingHistorico: false,
        errorHistorico: action.payload
    };


        default:
            return state;
    }
};
