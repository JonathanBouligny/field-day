import { StrictMode } from "react";
import { createRoot, type Root } from "react-dom/client";
import { createLDReactProvider } from "@launchdarkly/react-sdk";
import "./index.css";
import App from "./App.tsx";
import { BrowserRouter } from "react-router";

const LdProvider = createLDReactProvider(
  import.meta.env.VITE_LD_CLIENT_SIDE_ID,
  { kind: "user", key: "web-anonymous" },
);

let root: Root | null = null;

export function mount(element: HTMLElement) {
  root = createRoot(element);
  root.render(
    <StrictMode>
      <LdProvider>
        <BrowserRouter>
          <App />
        </BrowserRouter>
      </LdProvider>
    </StrictMode>,
  );
}

export function unmount() {
  root?.unmount();
  root = null;
}
