# Angular Coding Standards — Technip Energies
> Conventions for the `tt-training-lab` Angular 21 frontend. Speckit agents must follow these rules when generating or editing any frontend code.

---

## File Naming

| Type       | Pattern                     | Example                     |
|------------|-----------------------------|-----------------------------|
| Component  | `<name>.component.ts`       | `energy-chart.component.ts` |
| Service    | `<name>.service.ts`         | `energy.service.ts`         |
| Model/Type | `<name>.model.ts`           | `facility.model.ts`         |
| Route file | `<name>.routes.ts`          | `app.routes.ts`             |

- Use **kebab-case** for all file names.
- One concept per file.

---

## Component Rules

- All components are **standalone** — no NgModules.
- Use `inject()` — never constructor injection.
- Use `signal()` for local state, `computed()` for derived state.
- Use `effect()` for side effects that react to signal changes — never `ngOnChanges`.
- Use `input()` / `output()` — never `@Input()` / `@Output()`.
- Use `viewChild()` — never `@ViewChild`.

```typescript
// ✅ Correct
@Component({ standalone: true, selector: 'app-facility-card', ... })
export class FacilityCardComponent {
  private energyService = inject(EnergyService);
  readonly facilities = signal<Facility[]>([]);
  readonly activeFacilities = computed(() => this.facilities().filter(f => f.status === 'active'));
  readonly data = input.required<ChartData>();
  private chart = viewChild(BaseChartDirective);
  constructor() {
    effect(() => { this.data(); this.chart()?.update(); });
  }
}
```

- Use `@if` / `@for` in templates — never `*ngIf` / `*ngFor`.

---

## TypeScript Naming

| Element           | Convention       | Example                        |
|-------------------|------------------|--------------------------------|
| Class / Component | PascalCase       | `EnergyChartComponent`         |
| Interface         | PascalCase (no I)| `Facility`, `MonthlyProduction`|
| Signal variable   | camelCase        | `isLoading`, `facilities`      |
| Constant          | UPPER_SNAKE_CASE | `MAX_RETRY_COUNT`              |
| Selector          | `app-` + kebab   | `app-energy-chart`             |

---

## Routing

- All routes are registered in `app.routes.ts`.
- Use lazy-loaded routes for new pages: `loadComponent: () => import('./feature/feature.component').then(m => m.FeatureComponent)`.
- Add a navigation link in `app.html` for every new route.

---

## Structure

```
src/app/
├─ app.ts                          ← Root component
├─ app.routes.ts
├─ energy.service.ts               ← Shared API service
└─ <feature>/                      ← One folder per feature
   ├─ feature.component.ts
   ├─ feature.component.html
   ├─ feature.component.scss
   └─ feature.model.ts
```

- Group by **feature**, not by type.
