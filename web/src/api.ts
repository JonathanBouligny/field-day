import type { FieldDay } from "./types";
export async function getFieldDays() : Promise<FieldDay[]> {
    const response = await fetch('/api/fielddays')
    if(!response.ok) throw new Error(`GET /api/fielddays failed: ${response.status}`)
        return response.json()
}