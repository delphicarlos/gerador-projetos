import { Routes } from '@angular/router';
import { ProjectListComponent } from './components/project-list/project-list.component';
import { ProjectFormComponent } from './components/project-form/project-form.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { authGuard } from './guards/auth.guard';

import { ImplementationListComponent } from './components/implementation-list/implementation-list.component';
import { ImplementationDetailComponent } from './components/implementation-detail/implementation-detail.component';

export const routes: Routes = [
    { path: '', redirectTo: '/projects', pathMatch: 'full' },
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'projects', component: ProjectListComponent, canActivate: [authGuard] },
    { path: 'projects/new', component: ProjectFormComponent, canActivate: [authGuard] },
    { path: 'projects/edit/:id', component: ProjectFormComponent, canActivate: [authGuard] },
    { path: 'implementations', component: ImplementationListComponent, canActivate: [authGuard] },
    { path: 'implementations/:id', component: ImplementationDetailComponent, canActivate: [authGuard] }
];
