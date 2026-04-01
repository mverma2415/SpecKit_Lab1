import { Component, effect, input, viewChild } from '@angular/core';
import { BaseChartDirective } from 'ng2-charts';
import { ChartData, ChartOptions } from 'chart.js';

@Component({
  selector: 'app-energy-chart',
  standalone: true,
  imports: [BaseChartDirective],
  styles: [':host { display: block; width: 100%; height: 100%; }'],
  template: `<canvas baseChart [data]="data()" [options]="options()" type="bar"></canvas>`
})
export class EnergyChartComponent {
  private readonly chart = viewChild(BaseChartDirective);
  readonly data = input.required<ChartData<'bar'>>();
  readonly options = input.required<ChartOptions<'bar'>>();

  constructor() {
    effect(() => {
      this.data();
      this.chart()?.update();
    });
  }
}
