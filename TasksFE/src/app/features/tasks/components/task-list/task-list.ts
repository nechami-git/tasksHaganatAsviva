import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TaskService } from '../../../../core/services/task';
import { TaskDTO } from '../../../../core/models/task.model';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './task-list.html'
})
export class TaskListComponent implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly cdr = inject(ChangeDetectorRef);

  allTasks: TaskDTO[] = [];
  pagedTasks: TaskDTO[] = [];
  displayMode: 'lazy' | 'all' = 'lazy';
  isLoading: boolean = false;

  totalTasksCount: number = 0;
  currentPage: number = 1;
  pageSize: number = 20;
  totalPages: number = 1;

  backendTime: string = '0';
  apiFetchTime: string = '0';
  renderTime: string = '0';

  ngOnInit(): void {
    this.loadTasks(); 
  }

  loadTasks(): void {
    if (this.displayMode === 'all') {
      this.loadAllTasksData(); 
    } else {
      this.loadLazyPage(this.currentPage); 
    }
  }

  loadAllTasksData(): void {
    this.isLoading = true;
    const startFetch = performance.now();

    this.taskService.getAllTasks().subscribe((response: any) => {
      this.apiFetchTime = (performance.now() - startFetch).toFixed(2);


      this.allTasks = response.tasks;
      this.totalTasksCount = this.allTasks.length;

      this.backendTime = response.serverTime ? response.serverTime.toString() : '0';

      this.isLoading = false;
      this.measureRenderTime();
    });
  }

  loadLazyPage(page: number): void {
    this.isLoading = true;
    const startFetch = performance.now();
    this.taskService.getTasksPaged(page, this.pageSize).subscribe((response: any) => {
      this.apiFetchTime = (performance.now() - startFetch).toFixed(2);

      this.pagedTasks = response.tasks;
      this.totalTasksCount = response.totalCount;
      this.currentPage = page;
      this.totalPages = Math.ceil(this.totalTasksCount / this.pageSize);

      this.backendTime = response.serverTime ? response.serverTime.toString() : 'N/A';

      this.isLoading = false;
      this.measureRenderTime();
    });
  }

  private measureRenderTime(): void {
    const startRender = performance.now();
    setTimeout(() => {
      this.renderTime = (performance.now() - startRender).toFixed(2);
      this.cdr.detectChanges();
    }, 0);
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.loadLazyPage(page);
    }
  }

  toggleDisplayMode(mode: 'lazy' | 'all'): void {
    this.displayMode = mode;
    this.currentPage = 1;
    this.loadTasks(); 
  }
}