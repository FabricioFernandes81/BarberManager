
import { TypeBarbearias } from "./Type/typeBarbearias";
import { EmpresaService } from "../services/EmpresaService";

export const AtualizarFiltroBarbearias = (field, value) => ({
    type: TypeBarbearias.ATUALIZAR_FILTRO,
    payload: {
        field,
        value
    }
});

export const LimparErroBarbearias = () => ({
    type: TypeBarbearias.LIMPAR_ERRO
});

export const ListarBarbearias = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().Barbearias;

        const pageNumber =
            parametros.pageNumber ??
            estado.paginacao.pageNumber;

        const pageSize =
            parametros.pageSize ??
            estado.paginacao.pageSize;

        const searchTerm =
            parametros.searchTerm ??
            estado.filtros.searchTerm;

        const status =
            parametros.status ??
            estado.filtros.status;

        const consulta = {
            pageNumber,
            pageSize,
            searchTerm,
            status
        };

        dispatch({
            type: TypeBarbearias.LISTAR_REQUEST,
            payload: consulta
        });

        try {
            const response = await EmpresaService.listar(consulta);

            dispatch({
                type: TypeBarbearias.LISTAR_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeBarbearias.LISTAR_FAILURE,
                payload:
                    error?.message ||
                    "Não foi possível carregar as barbearias."
            });

            throw error;
        }
    };
};
