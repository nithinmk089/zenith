// In: src/app/core/services/workflow-state.service.ts

import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

// Define an interface for our WorkflowState object for strong typing
export interface WorkflowState {
  publicId: string;
  name: string;
  order: number;
}

@Injectable({
  providedIn: 'root'
})
export class WorkflowStateService {
  private getBaseUrl(projectPublicId: string): string {
    return `https://localhost:7001/api/projects/${projectPublicId}/workflowstates`;
  }

  constructor(private http: HttpClient) { }

  getStates(projectPublicId: string): Observable<WorkflowState[]> {
    return this.http.get<WorkflowState[]>(this.getBaseUrl(projectPublicId));
  }

  createState(projectPublicId: string, name: string): Observable<WorkflowState> {
    return this.http.post<WorkflowState>(this.getBaseUrl(projectPublicId), { name });
  }

  reorderStates(projectPublicId: string, publicIds: string[]): Observable<void> {
    return this.http.put<void>(`${this.getBaseUrl(projectPublicId)}/reorder`, { publicIds });
  }

  deleteState(projectPublicId: string, publicId: string): Observable<void> {
    return this.http.delete<void>(`${this.getBaseUrl(projectPublicId)}/${publicId}`);
  }
}