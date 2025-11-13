import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { ModalComponent } from './components/modal/modal.component';


@NgModule({
  declarations: [
    MainLayoutComponent,
    ModalComponent
  ],
  imports: [
    CommonModule,
    RouterModule,
  ],
  exports: [
    MainLayoutComponent,
    ModalComponent
  ]
})
export class SharedModule { }