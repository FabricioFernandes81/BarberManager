
import { TypeDashboard } from "./Type/typeDashboard";
import { DashboardService } from "../services/DashboardService";

export const LimparErroDashboard = () => ({
    type: TypeDashboard.LIMPAR_ERRO
});

export const ObterResumoDashboard = () => {
    return async (dispatch) => {
        dispatch({
            type: TypeDashboard.RESUMO_REQUEST
        });

        try {
            const response = await DashboardService.obterResumo();

            dispatch({
                type: TypeDashboard.RESUMO_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeDashboard.RESUMO_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar o resumo do Dashboard."
            });

            return null;
        }
    };
};


export const ObterHistoricoDashboard = (meses = 12) => {
    return async (dispatch) => {
        dispatch({
            type: TypeDashboard.HISTORICO_REQUEST
        });

        try {
            const response = await DashboardService.obterHistorico(meses);

            dispatch({
                type: TypeDashboard.HISTORICO_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeDashboard.HISTORICO_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar o histórico do Dashboard."
            });

            return null;
        }
    };
};