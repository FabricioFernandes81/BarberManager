
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

import BarbeariaPublicaService from "../../../services/public/BarbeariaPublicaService";

import "./styles.css";

function BarbeariaPage() {
    const { slug } = useParams();

    const [barbearia, setBarbearia] = useState(null);
    const [carregando, setCarregando] = useState(true);
    const [erro, setErro] = useState("");

    useEffect(() => {
        let ativo = true;

        async function carregarBarbearia() {
            try {
                setCarregando(true);
                setErro("");
                setBarbearia(null);

                const resultado =
                    await BarbeariaPublicaService.obterPorSlug(slug);

                if (ativo) {
                    setBarbearia(resultado);
                }
            } catch (error) {
                if (ativo) {
                    setErro(
                        error.message ||
                        "Não foi possível carregar os dados da barbearia."
                    );
                }
            } finally {
                if (ativo) {
                    setCarregando(false);
                }
            }
        }

        carregarBarbearia();

        return () => {
            ativo = false;
        };
    }, [slug]);

    if (carregando) {
        return (
            <section className="barbearia-publica">
                <div className="barbearia-estado">
                    <div className="barbearia-spinner" />
                    <p>Carregando barbearia...</p>
                </div>
            </section>
        );
    }

    if (erro || !barbearia) {
        return (
            <section className="barbearia-publica">
                <div className="barbearia-estado">
                    <h1>Barbearia não encontrada</h1>
                    <p>
                        {erro ||
                            "Não foi possível localizar esta barbearia."}
                    </p>
                </div>
            </section>
        );
    }

    return (
        <section className="barbearia-publica">
            <div className="barbearia-card">
                <div className="barbearia-logo-container">
                    {barbearia.logoUrl ? (
                        <img
                            src={barbearia.logoUrl}
                            alt={`Logotipo de ${barbearia.nomeFantasia}`}
                            className="barbearia-logo"
                        />
                    ) : (
                        <div className="barbearia-logo-placeholder">
                            {barbearia.nomeFantasia?.charAt(0) || "B"}
                        </div>
                    )}
                </div>

                <div className="barbearia-informacoes">
                    <h1>{barbearia.nomeFantasia}</h1>

                    {barbearia.telefone && (
                        <p>
                            <strong>Telefone:</strong>{" "}
                            {barbearia.telefone}
                        </p>
                    )}

                    <span className="barbearia-status">
                        Agendamentos online
                    </span>
                </div>
            </div>
        </section>
    );
}

export default BarbeariaPage;
