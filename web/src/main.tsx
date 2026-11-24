import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { createLDReactProvider } from "@launchdarkly/react-sdk";
import "./index.css";
import App from "./App.tsx";

const LdProvider = createLDReactProvider(
  import.meta.env.VITE_LD_CLIENT_SIDE_ID,
  { kind: "user", key: "web-anonymous" },
);

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <LdProvider>
      <App />
    </LdProvider>
  </StrictMode>,
);
