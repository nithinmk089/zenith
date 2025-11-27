import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ProjectViewComponent } from './project-view/project-view.component';
import { BoardComponent } from './board/board.component';
import { SettingsComponent } from './settings/settings.component';

const routes: Routes = [
  { 
    path: '', 
    component: ProjectViewComponent,
    children: [
      { path: 'board', component: BoardComponent },
      { path: 'settings', component: SettingsComponent },
      { path: '', redirectTo: 'board', pathMatch: 'full' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ProjectRoutingModule { }