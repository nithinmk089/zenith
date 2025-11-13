import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class WorkItemService {
  private apiUrl = 'https://localhost:7001/api/workitems';

  constructor(private http: HttpClient) { }

  updateState(workItemId: string, newStateId: string) {
    return this.http.put(`${this.apiUrl}/${workItemId}/state`, { newStatePublicId: newStateId });
  }
}