import { inject, Injectable, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Facility, MonthlyProduction } from './facility.model';

export type { Facility, MonthlyProduction };


@Injectable({ providedIn: 'root' })
export class EnergyService {
  private http = inject(HttpClient);
  private platformId = inject(PLATFORM_ID);

  private get apiUrl(): string {
    return isPlatformBrowser(this.platformId)
      ? '/api/energy'
      : 'http://localhost:5055/api/energy';
  }

  getFacilities(): Observable<Facility[]> {
    return this.http.get<Facility[]>(`${this.apiUrl}/facilities`);
  }

  getMonthlyProduction(): Observable<MonthlyProduction[]> {
    return this.http.get<MonthlyProduction[]>(`${this.apiUrl}/monthly-production`);
  }

}
