import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-modal',
  standalone: false,
  templateUrl: './modal.component.html',
  styleUrl: './modal.component.scss'
})

export class ModalComponent {
  @Input() isOpen = false;
  @Input() title = 'Modal Title';
  @Input() size: 'md' | 'lg' | 'xl' | '2xl' | '3xl' | '4xl' | '5xl' = 'lg';
  @Input() canExpand = false;
  @Output() modalClose = new EventEmitter<void>();

  isFullScreen = false;

  close(): void {
    this.isFullScreen = false;
    this.isOpen = false;
    this.modalClose.emit();
  }

  toggleFullScreen(): void {
    this.isFullScreen = !this.isFullScreen;
  }
}