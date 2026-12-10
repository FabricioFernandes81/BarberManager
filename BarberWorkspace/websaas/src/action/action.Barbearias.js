
import { TypeBarbearias } from "./Type/typeBarbearias";
import { EmpresaService } from "../services/EmpresaService";

export const AtualizarFiltroBarbearias = (field, value) => ({
    type: TypeBarbearias.ATUALIZAR_FILTRO,
    payload: { field, value }
});

export const LimparErroBarbearias = () => ({
    type: TypeBarbearias.LIMPAR_ERRO
});

export const LimparResultadoAcessoBarbearia = () => ({
    type: TypeBarbearias.LIMPAR_RESULTADO_ACESSO
});

export const ListarBarbearias = (parametros = {}) => {
    return async (dispatch, getState) => {
        const estado = getState().Barbearias;

        const consulta = {
            pageNumber: parametros.pageNumber ?? estado.paginacao.pageNumber,
            pageSize: parametros.pageSize ?? estado.paginacao.pageSize,
            searchTerm: parametros.searchTerm ?? estado.filtros.searchTerm,
            status: parametros.status ?? estado.filtros.status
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
                payload: error?.message ||
                    "Não foi possível carregar as barbearias."
            });

            return null;
        }
    };
};

export const AlterarAcessoBarbearia = (
    empresaId,
    habilitarAcesso,
    motivo = null
) => {
    return async (dispatch, getState) => {
        const estado = getState().Barbearias;

        // Evita duas alterações simultâneas.
        if (estado.alteracaoAcesso.loading) {
            return null;
        }

        dispatch({
            type: TypeBarbearias.ALTERAR_ACESSO_REQUEST,
            payload: { empresaId }
        });

        try {
            const response = await EmpresaService.alterarAcesso(
                empresaId,
                { habilitarAcesso, motivo }
            );

            dispatch({
                type: TypeBarbearias.ALTERAR_ACESSO_SUCCESS,
                payload: {
                    empresaId,
                    habilitarAcesso,
                    mensagem: response?.mensagem ||
                        "Acesso atualizado com sucesso."
                }
            });

            // Atualiza a listagem usando os filtros e a página atuais.
            await dispatch(ListarBarbearias());

            return response;
        } catch (error) {
            dispatch({
                type: TypeBarbearias.ALTERAR_ACESSO_FAILURE,
                payload: error?.message ||
                    "Não foi possível alterar o acesso da barbearia."
            });

            return null;
        }
    };
    
    
};


export const LimparDetalhesBarbearia = () => ({
    type: TypeBarbearias.LIMPAR_DETALHES
});

export const ObterDetalhesBarbearia = (empresaId) => {
    return async (dispatch) => {
        if (!empresaId) {
            dispatch({
                type: TypeBarbearias.DETALHES_FAILURE,
                payload: "Identificador da barbearia não informado."
            });

            return null;
        }

        dispatch({
            type: TypeBarbearias.DETALHES_REQUEST
        });

        try {
            const response = await EmpresaService.obterDetalhes(empresaId);

            dispatch({
                type: TypeBarbearias.DETALHES_SUCCESS,
                payload: response
            });

            return response;
        } catch (error) {
            dispatch({
                type: TypeBarbearias.DETALHES_FAILURE,
                payload: error?.message ||
                    "Não foi possível carregar os detalhes da barbearia."
            });

            return null;
        }
    };
};
