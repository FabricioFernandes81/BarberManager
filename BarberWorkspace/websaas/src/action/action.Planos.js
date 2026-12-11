
import { TypePlanos } from "./Type/typePlanos";
import { PlanoService } from "../services/PlanoService";

export const AtualizarFiltroPlanos = (field, value) => ({
    type: TypePlanos.ATUALIZAR_FILTRO,
    payload: { field, value }
});

export const LimparErroPlanos = () => ({
    type: TypePlanos.LIMPAR_ERRO
});

export const ListarPlanos = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().Planos;

        const consulta = {
            pageNumber:
                parametros.pageNumber ??
                estado.paginacao.pageNumber,

            pageSize:
                parametros.pageSize ??
                estado.paginacao.pageSize,

            searchTerm:
                parametros.searchTerm ??
                estado.filtros.searchTerm,

            status:
                parametros.status ??
                estado.filtros.status,

            sortBy:
                parametros.sortBy ??
                estado.filtros.sortBy
        };

        dispatch({
            type: TypePlanos.LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response = await PlanoService.listar(consulta);

            dispatch({
                type: TypePlanos.LISTAR_SUCCESS,
                payload: response
            });

            return response;

        } catch (error) {
            dispatch({
                type: TypePlanos.LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar os planos."
            });

            return null;
        }
    };
};
