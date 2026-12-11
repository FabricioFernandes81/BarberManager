
import { TypeFaturas } from "./Type/typeFaturas";
import { FaturaService } from "../services/FaturaService";

export const LimparErroFaturas = () => ({
    type: TypeFaturas.LIMPAR_ERRO
});

export const LimparDetalhesFatura = () => ({
    type: TypeFaturas.LIMPAR_DETALHES
});

export const ListarFaturasPorAssinatura = (
    assinaturaId,
    parametros = {}
) => {
    return async (dispatch, getState) => {
        const estado = getState().Faturas;

        const consulta = {
            pageNumber: parametros.pageNumber ??
                estado.paginacao.pageNumber,
            pageSize: parametros.pageSize ??
                estado.paginacao.pageSize
        };

        dispatch({
            type: TypeFaturas.LISTAR_REQUEST,
            payload: { assinaturaId }
        });

        try {
            const response =
                await FaturaService.listarPorAssinatura(
                    assinaturaId,
                    consulta
                );

            dispatch({
                type: TypeFaturas.LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeFaturas.LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar as faturas."
            });

            return null;
        }
    };
};

export const ObterDetalhesFatura = (faturaId) => {
    return async (dispatch) => {
        dispatch({
            type: TypeFaturas.DETALHES_REQUEST
        });

        try {
            const response =
                await FaturaService.obterDetalhes(faturaId);

            dispatch({
                type: TypeFaturas.DETALHES_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeFaturas.DETALHES_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar os detalhes da fatura."
            });

            return null;
        }
    };

    
};


export const ObterStatusPagamentoFatura = (faturaId) => {
    return async (dispatch) => {
        dispatch({
            type: TypeFaturas.OBTER_STATUS_REQUEST
        });

        try {
            const response = await FaturaService.obterStatus(faturaId);

            dispatch({
                type: TypeFaturas.OBTER_STATUS_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeFaturas.OBTER_STATUS_FAILURE,
                payload: error?.message ||
                    "Não foi possível consultar o status do pagamento."
            });

            return null;
        }
    };
};

export const ListarTentativasPagamentoFatura = (faturaId) => {
    return async (dispatch) => {
        dispatch({
            type: TypeFaturas.LISTAR_TENTATIVAS_REQUEST
        });

        try {
            const response = await FaturaService.listarTentativas(faturaId);

            dispatch({
                type: TypeFaturas.LISTAR_TENTATIVAS_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeFaturas.LISTAR_TENTATIVAS_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar as tentativas de pagamento."
            });

            return null;
        }
    };
};

export const LimparPagamento = () => ({
    type: TypeFaturas.LIMPAR_PAGAMENTO
});

export const ListarFaturasGlobais = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().Faturas;

        const consulta = {
            pageNumber: parametros.pageNumber ??
                estado.faturasGlobaisPaginacao.pageNumber,
            pageSize: parametros.pageSize ??
                estado.faturasGlobaisPaginacao.pageSize,
            searchTerm: parametros.searchTerm ??
                estado.filtrosGlobais.searchTerm,
            status: parametros.status ??
                estado.filtrosGlobais.status
        };

        dispatch({
            type: TypeFaturas.GLOBAL_LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response = await FaturaService.listarGlobal(consulta);

            dispatch({
                type: TypeFaturas.GLOBAL_LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeFaturas.GLOBAL_LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar as faturas."
            });

            return null;
        }
    };
};