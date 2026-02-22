import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ListComponent as DiagnosticListComponent } from './pages/list/list.component';
import { DetailComponent as DiagnosticDetailComponent } from './pages/detail/detail.component';
import { CreateComponent as DiagnosticCreateComponent } from './pages/create/create.component';
import { SubmitComponent as DiagnosticSubmitComponent } from './pages/submit/submit.component';

const routes: Routes = [
  {
    path: '',
    component: DiagnosticListComponent
  },
  {
    path: 'create',
    component: DiagnosticCreateComponent
  },
  {
    path: ':id',
    component: DiagnosticDetailComponent
  },
  {
    path: ':id/submit',
    component: DiagnosticSubmitComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DiagnosticRoutingModule { }
