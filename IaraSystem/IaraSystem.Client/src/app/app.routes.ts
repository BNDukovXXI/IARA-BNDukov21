import { Routes } from '@angular/router';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ShipsComponent } from './ships/ships.component';
import { ReportsComponent } from './reports/reports.component';
import { InspectionsComponent } from './inspections/inspections.component';
import { PermitsComponent } from './permits/permits.component';
import { TicketsComponent } from './tickets/tickets.component';
import { FishingTripsComponent } from './fishing-trips/fishing-trips.component';
import { RecreationalFishingComponent } from './recreational-fishing/recreational-fishing.component';

export const routes: Routes = [
    { path: '', component: DashboardComponent },
    { path: 'ships', component: ShipsComponent },
    { path: 'permits', component: PermitsComponent },
    { path: 'tickets', component: TicketsComponent },
    { path: 'fishing-trips', component: FishingTripsComponent }, // LogBook
    { path: 'recreational-fishing', component: RecreationalFishingComponent },
    { path: 'inspections', component: InspectionsComponent },
    { path: 'reports', component: ReportsComponent },
    { path: '**', redirectTo: '' }
];
