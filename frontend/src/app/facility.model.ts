export interface Facility {
  id: number;
  name: string;
  location: string;
  type: string;
  status: 'active' | 'maintenance' | 'offline';
  capacityMW: number;
}

export interface MonthlyProduction {
  month: string;
  productionMWh: number;
  consumptionMWh: number;
}
