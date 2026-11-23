export type FieldDayStatus = 0 | 1 | 2;
export const STATUS_NAMES = ["Draft", "Published", "Error"] as const;
export type FieldDay = {
  id: string;
  date: string;
  status: FieldDayStatus;
};
