import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { DashboardComponent } from './components/dashboard/dashboard';
import { AnalysisComponent } from './components/analysis/analysis';
import { LogoutSuccessComponent } from './components/logout-success/logout-success';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  { path: 'login', component: LoginComponent },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'analysis', component: AnalysisComponent },
  { path: 'logout-success', component: LogoutSuccessComponent },
  { path: '**', redirectTo: '' }
];