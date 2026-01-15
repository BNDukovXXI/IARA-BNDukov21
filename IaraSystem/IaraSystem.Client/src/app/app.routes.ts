import { Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ShipsComponent } from './ships/ships.component';
import { ReportsComponent } from './reports/reports.component';
import { InspectionsComponent } from './inspections/inspections.component';

export const routes: Routes = [
    { path: '', component: DashboardComponent },
    { path: 'ships', component: ShipsComponent },
    { path: 'inspections', component: InspectionsComponent },
    { path: 'reports', component: ReportsComponent },
    { path: '**', redirectTo: '' }
];
