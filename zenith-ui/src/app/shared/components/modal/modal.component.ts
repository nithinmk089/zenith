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
  @Output() modalClose = new EventEmitter<void>();

  close(): void {
    this.isOpen = false;
    this.modalClose.emit();
  }
}