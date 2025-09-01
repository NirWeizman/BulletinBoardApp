import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdListComponent } from './components/ad-list/ad-list.component';
import { AdFormComponent } from './components/ad-form/ad-form.component';
import { AdDetailComponent } from './components/ad-detail/ad-detail.component';

const routes: Routes = [
    { path: '', redirectTo: '/ads', pathMatch: 'full' },
    { path: 'ads', component: AdListComponent },
    { path: 'ads/new', component: AdFormComponent },
    { path: 'ads/:id', component: AdDetailComponent },
    { path: 'ads/:id/edit', component: AdFormComponent }
];

@NgModule({
    imports: [RouterModule.forRoot(routes)],
    exports: [RouterModule]
})
export class AppRoutingModule { }
