
import { render, screen } from "@testing-library/react";

import App from "./App";
import AppProviders from "./app/providers/AppProviders";

test("renders the BarberManager public page", () => {
    render(
        <AppProviders>
            <App />
        </AppProviders>
    );

    expect(
        screen.getByRole("heading", {
            name: "BarberManager"
        })
    ).toBeInTheDocument();
});
