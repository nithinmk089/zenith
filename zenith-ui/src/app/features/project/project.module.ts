import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { ProjectRoutingModule } from './project-routing.module';
import { ProjectViewComponent } from './project-view/project-view.component';
import { BoardComponent } from './board/board.component';

@NgModule({
  declarations: [
    ProjectViewComponent,
    BoardComponent
  ],
  imports: [
    CommonModule,
    ProjectRoutingModule,
    DragDropModule 
  ]
})
export class ProjectModule { }