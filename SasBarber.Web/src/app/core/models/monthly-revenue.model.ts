export interface MonthlyRevenuePoint {
  year: number;
  month: number;
  label: string; // "Jan/26" — já formatado pelo backend
  total: number;
}
