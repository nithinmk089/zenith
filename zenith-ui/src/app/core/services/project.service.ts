import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProjectMember } from '../models/work-item.model';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {
  private apiUrl = 'https://localhost:7001/api/Projects';

  constructor(private http: HttpClient) { }

  getProjects(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  createProject(projectData: { name: string, description?: string }): Observable<any> {
    return this.http.post<any>(this.apiUrl, projectData);
  }

  getProjectById(id: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }
  
  updateProject(id: string, data: { name: string, description: string | null }): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, data);
  }

  getProjectMembers(id: string): Observable<ProjectMember[]> {
    return this.http.get<ProjectMember[]>(`${this.apiUrl}/${id}/members`);
  }
}