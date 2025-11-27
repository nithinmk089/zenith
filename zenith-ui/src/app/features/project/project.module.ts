import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ProjectRoutingModule } from './project-routing.module';
import { ProjectViewComponent } from './project-view/project-view.component';
import { BoardComponent } from './board/board.component';
import { ReactiveFormsModule } from '@angular/forms';
import { WorkItemDetailComponent } from './work-item-detail/work-item-detail.component';
import { SharedModule } from '../../shared/shared.module';
import { SettingsComponent } from './settings/settings.component';

@NgModule({
  declarations: [
    ProjectViewComponent,
    BoardComponent,
    WorkItemDetailComponent,
    SettingsComponent
  ],
  imports: [
    CommonModule,
    ProjectRoutingModule,
    DragDropModule,
    ReactiveFormsModule,
    SharedModule
  ]
})
export class ProjectModule { }