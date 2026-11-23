import type { FieldDay } from "./types";
export async function getFieldDays(): Promise<FieldDay[]> {
  // fetch without a full url respolves the relative path to the same path as the page that requested it
  const response = await fetch("/api/fielddays");
  if (!response.ok)
    throw new Error(`GET /api/fielddays failed: ${response.status}`);
  return response.json();
}
