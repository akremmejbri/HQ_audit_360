import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ListComponent as CriteriaListComponent } from './pages/list/list.component';
import { DetailComponent as CriteriaDetailComponent } from './pages/detail/detail.component';
import { CreateComponent as CriteriaCreateComponent } from './pages/create/create.component';

const routes: Routes = [
  {
    path: '',
    component: CriteriaListComponent
  },
  {
    path: 'create',
    component: CriteriaCreateComponent
  },
  {
    path: ':id',
    component: CriteriaDetailComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CriteriaRoutingModule { }
