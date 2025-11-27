import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkItemDetails } from '../../core/models/work-item.model';

@Injectable({ providedIn: 'root' })
export class WorkItemService {
  private apiUrl = 'https://localhost:7001/api/workitems';

  constructor(private http: HttpClient) { }
  create(projectPublicId: string, title: string): Observable<any> {
    return this.http.post(`${this.apiUrl}?projectPublicId=${projectPublicId}`, { title });
  }
  updateState(workItemId: string, newStateId: string) {
    return this.http.put(`${this.apiUrl}/${workItemId}/state`, { newStatePublicId: newStateId });
  }
  getDetails(id: string): Observable<WorkItemDetails> {
    return this.http.get<WorkItemDetails>(`${this.apiUrl}/${id}`);
  }
  updateDetails(id: string, data: { title: string, description: string | null }): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, data);
  }
}