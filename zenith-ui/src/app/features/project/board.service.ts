import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BoardService {
  private baseUrl = 'https://localhost:7001/api/projects';

  constructor(private http: HttpClient) { }

  getBoard(projectPublicId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${projectPublicId}/board`);
  }
}