import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TaskDTO } from '../models/task.model';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'https://localhost:7167/api/tasks'; 

  getAllTasks(): Observable<TaskDTO[]> {
    return this.http.get<TaskDTO[]>(`${this.baseUrl}/all`);
  }

  getTasksPaged(page: number, pageSize: number): Observable<{ tasks: TaskDTO[], totalCount: number }> {
  let params = new HttpParams().set('page', page.toString()).set('pageSize', pageSize.toString());
  return this.http.get<{ tasks: TaskDTO[], totalCount: number }>(`${this.baseUrl}/paged`, { params });
}
}