import { Component, computed, inject, OnInit, PLATFORM_ID, signal } from '@angular/core';
import { DecimalPipe, isPlatformBrowser } from '@angular/common';
import { ChartData, ChartOptions } from 'chart.js';
import { Facility, MonthlyProduction } from './facility.model';
import { EnergyService } from './energy.service';
import { EnergyChartComponent } from './energy-chart.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [DecimalPipe, EnergyChartComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  private platformId = inject(PLATFORM_ID);
  private energyService = inject(EnergyService);
  readonly isBrowser = isPlatformBrowser(this.platformId);

  facilities = signal<Facility[]>([]);
  monthlyProduction = signal<MonthlyProduction[]>([]);
  error = signal<string | null>(null);

  barChartOptions: ChartOptions<'bar'> = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'top', align: 'end' },
      tooltip: {
        callbacks: {
          label: (ctx) => `${ctx.dataset.label}: ${(ctx.parsed.y ?? 0).toLocaleString('en-US')} MWh`
        }
      }
    },
    scales: {
      x: { grid: { display: false }, ticks: { color: '#6b7280' } },
      y: {
        grid: { color: '#e5e7eb' },
        ticks: {
          color: '#6b7280',
          callback: (value) => `${(+value / 1000).toFixed(0)}k`
        }
      }
    }
  };

  barChartData: ChartData<'bar'> = { labels: [], datasets: [] };

  ngOnInit(): void {
    this.energyService.getFacilities().subscribe({
      next: data => { this.facilities.set(data); },
      error: err => { this.error.set('Failed to load facilities: ' + (err.message ?? err.status)); console.error(err); }
    });
    this.energyService.getMonthlyProduction().subscribe({
      next: data => {
        this.monthlyProduction.set(data);
        this.barChartData = {
          labels: data.map(d => d.month),
          datasets: [
            {
              label: 'Production',
              data: data.map(d => d.productionMWh),
              backgroundColor: '#2563eb',
              borderRadius: 4,
              maxBarThickness: 40
            },
            {
              label: 'Consumption',
              data: data.map(d => d.consumptionMWh),
              backgroundColor: '#41ce58',
              borderRadius: 4,
              maxBarThickness: 40
            }
          ]
        };
      },
      error: err => { this.error.set('Failed to load production: ' + (err.message ?? err.status)); console.error(err); }
    });
  }

  readonly totalProduction = computed(() =>
    this.monthlyProduction().reduce((s, d) => s + d.productionMWh, 0)
  );

  readonly totalConsumption = computed(() =>
    this.monthlyProduction().reduce((s, d) => s + d.consumptionMWh, 0)
  );

  readonly activeFacilitiesCount = computed(() =>
    this.facilities().filter(f => f.status === 'active').length
  );

  readonly totalCapacity = computed(() =>
    this.facilities().reduce((s, f) => s + f.capacityMW, 0)
  );

  readonly monthlyGrowth = computed(() => {
    const data = this.monthlyProduction();
    if (data.length < 2) return '—';
    const prev = data[data.length - 2].productionMWh;
    const curr = data[data.length - 1].productionMWh;
    const pct = ((curr - prev) / prev) * 100;
    return (pct >= 0 ? '+' : '') + pct.toFixed(1) + '%';
  });

  readonly isMonthlyGrowthNegative = computed(() => {
    const data = this.monthlyProduction();
    if (data.length < 2) return false;
    return data[data.length - 1].productionMWh < data[data.length - 2].productionMWh;
  });
}
