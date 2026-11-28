import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router";
import { vi, it, expect } from "vitest";
import App from "./App";
import { useBoolVariation } from "@launchdarkly/react-sdk";

vi.mock("./api", () => ({
  getFieldDays: vi
    .fn()
    .mockResolvedValue([{ id: "a1", date: "2026-12-05", status: 0 }]),
}));

vi.mock("@launchdarkly/react-sdk", () => ({
  useBoolVariation: () => false,
}));

it("renders the list page at /", async () => {
  render(<App />, { wrapper: MemoryRouter });
  expect(await screen.findByText("2026-12-05")).toBeInTheDocument();
  expect(screen.queryByText("a1")).not.toBeInTheDocument();
});

it("renders the create form at /new", () => {
  render(
    <MemoryRouter initialEntries={["/new"]}>
      <App />
    </MemoryRouter>,
  );

  expect(screen.getByRole("button", { name: "Create" })).toBeInTheDocument();
});
