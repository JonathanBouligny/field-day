import type { FieldDay, FieldDayStatus } from "./types";
export async function getFieldDays(): Promise<FieldDay[]> {
  // fetch without a full url respolves the relative path to the same path as the page that requested it
  const response = await fetch("/api/fielddays");
  if (!response.ok)
    throw new Error(`GET /api/fielddays failed: ${response.status}`);
  return response.json();
}

export async function createFieldDay(
  date: string,
  status: FieldDayStatus,
): Promise<FieldDay> {
  const response = await fetch("/api/fielddays", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${import.meta.env.VITE_DEV_TOKEN}`,
    },
    body: JSON.stringify({ date, status }),
  });

  if (!response.ok)
    throw new Error(`Post /api/fielddays failed: ${response.status}`);
  return response.json();
}
