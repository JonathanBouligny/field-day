import { render, screen } from "@testing-library/react";
import { vi, it, expect } from "vitest";
import FieldDayList from "./FieldDayList";
import { useBoolVariation } from "@launchdarkly/react-sdk";
import { MemoryRouter } from "react-router";

vi.mock("./api", () => ({
  getFieldDays: vi
    .fn()
    .mockResolvedValue([{ id: "a1", date: "2026-12-05", status: 0 }]),
}));

vi.mock("@launchdarkly/react-sdk", () => ({ useBoolVariation: () => true }));

it("shows the rows and Id column when the flag is on", async () => {
  render(<FieldDayList />);
  expect(await screen.findByText("2026-12-05")).toBeInTheDocument();
  expect(screen.getByText("a1")).toBeInTheDocument();
});
