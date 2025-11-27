import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-avatar',
  standalone: false,
  templateUrl: './avatar.component.html',
  styleUrl: './avatar.component.scss',
})
export class AvatarComponent {
  @Input() name: string | null = null;
  initials = '?';
  bgColor = 'bg-gray-200 text-gray-500 border-gray-300';
  
  private colors = [
    'bg-red-100 text-red-600 border-red-200',
    'bg-blue-100 text-blue-600 border-blue-200',
    'bg-green-100 text-green-600 border-green-200',
    'bg-yellow-100 text-yellow-600 border-yellow-200',
    'bg-purple-100 text-purple-600 border-purple-200',
    'bg-pink-100 text-pink-600 border-pink-200',
  ];

  ngOnChanges(): void {
    if (this.name) {
      this.initials = this.name.split(' ').map(n => n[0]).join('').substring(0, 2).toUpperCase();
      const charCodeSum = this.name.split('').reduce((acc, char) => acc + char.charCodeAt(0), 0);
      this.bgColor = this.colors[charCodeSum % this.colors.length];
    } else {
      this.initials = '?';
      this.bgColor = 'bg-gray-200 text-gray-500 border-gray-300';
    }
  }
}
