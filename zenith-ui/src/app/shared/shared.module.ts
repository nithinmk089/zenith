import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { ModalComponent } from './components/modal/modal.component';
import { AuthLayoutComponent } from './layouts/auth-layout/auth-layout.component';
import { AvatarComponent } from './components/avatar/avatar.component';


@NgModule({
  declarations: [
    MainLayoutComponent,
    ModalComponent,
    AuthLayoutComponent,
    AvatarComponent
  ],
  imports: [
    CommonModule,
    RouterModule,
  ],
  exports: [
    MainLayoutComponent,
    ModalComponent,
    AuthLayoutComponent,
    AvatarComponent
  ]
})
export class SharedModule { }