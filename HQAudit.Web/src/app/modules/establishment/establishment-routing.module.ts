import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ListComponent as EstablishmentListComponent } from './pages/list/list.component';
import { DetailComponent as EstablishmentDetailComponent } from './pages/detail/detail.component';
import { CreateComponent as EstablishmentCreateComponent } from './pages/create/create.component';
import { EditComponent as EstablishmentEditComponent } from './pages/edit/edit.component';

const routes: Routes = [
  {
    path: '',
    component: EstablishmentListComponent
  },
  {
    path: 'create',
    component: EstablishmentCreateComponent
  },
  {
    path: ':id',
    component: EstablishmentDetailComponent
  },
  {
    path: ':id/edit',
    component: EstablishmentEditComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class EstablishmentRoutingModule { }
