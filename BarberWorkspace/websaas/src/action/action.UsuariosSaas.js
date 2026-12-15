import { TypeUsuariosSaas } from "./Type/typeUsuariosSaas";
import { UsuarioSaasService } from "../services/UsuarioSaasService";

export const AtualizarFiltroUsuariosSaas = (field, value) => ({
    type: TypeUsuariosSaas.ATUALIZAR_FILTRO,
    payload: { field, value }
});

export const LimparErroUsuariosSaas = () => ({
    type: TypeUsuariosSaas.LIMPAR_ERRO
});

export const ListarUsuariosSaas = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().UsuariosSaas;

        const consulta = {
            pageNumber: parametros.pageNumber ??
                estado.paginacao.pageNumber,

            pageSize: parametros.pageSize ??
                estado.paginacao.pageSize,

            searchTerm: parametros.searchTerm ??
                estado.filtros.searchTerm
        };

        dispatch({
            type: TypeUsuariosSaas.LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response = await UsuarioSaasService.listar(consulta);

            dispatch({
                type: TypeUsuariosSaas.LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeUsuariosSaas.LISTAR_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar os usuários."
            });

            return null;
        }
    };
};