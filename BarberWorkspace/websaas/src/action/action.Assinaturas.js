
import { TypeAssinaturas } from "./Type/typeAssinaturas";
import { AssinaturaService } from "../services/AssinaturaService";

export const AtualizarFiltroAssinaturas = (field, value) => ({
    type: TypeAssinaturas.ATUALIZAR_FILTRO,
    payload: { field, value }
});

export const LimparErroAssinaturas = () => ({
    type: TypeAssinaturas.LIMPAR_ERRO
});

export const ListarAssinaturas = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().Assinaturas;

        const consulta = {
            pageNumber: parametros.pageNumber ?? estado.paginacao.pageNumber,
            pageSize: parametros.pageSize ?? estado.paginacao.pageSize,
            searchTerm: parametros.searchTerm ?? estado.filtros.searchTerm,
            status: parametros.status ?? estado.filtros.status,
            sortBy: parametros.sortBy ?? estado.filtros.sortBy
        };

        dispatch({
            type: TypeAssinaturas.LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response = await AssinaturaService.listar(consulta);

            dispatch({
                type: TypeAssinaturas.LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeAssinaturas.LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar as assinaturas."
            });

            return null;
        }
    };
};
