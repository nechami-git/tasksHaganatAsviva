import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-task-summary',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './task-summary.html', 
styleUrls: []
})
export class TaskSummaryComponent {
  @Input() count: number = 0;
}