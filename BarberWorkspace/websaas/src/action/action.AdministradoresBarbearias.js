
import { TypeAdministradoresBarbearias } from "./Type/typeAdministradoresBarbearias";
import { AdministradoresBarbeariasService } from "../services/AdministradoresBarbeariasService";

export const AtualizarFiltroAdministradoresBarbearias = (field, value) => ({
    type: TypeAdministradoresBarbearias.ATUALIZAR_FILTRO,
    payload: { field, value }
});

export const LimparErroAdministradoresBarbearias = () => ({
    type: TypeAdministradoresBarbearias.LIMPAR_ERRO
});

export const ListarAdministradoresBarbearias = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().AdministradoresBarbearias;

        const consulta = {
            pageNumber: parametros.pageNumber ??
                estado.paginacao.pageNumber,

            pageSize: parametros.pageSize ??
                estado.paginacao.pageSize,

            searchTerm: parametros.searchTerm ??
                estado.filtros.searchTerm
        };

        dispatch({
            type: TypeAdministradoresBarbearias.LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response =
                await AdministradoresBarbeariasService.listar(consulta);

            dispatch({
                type: TypeAdministradoresBarbearias.LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeAdministradoresBarbearias.LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar os administradores das barbearias."
            });

            return null;
        }
    };
};
