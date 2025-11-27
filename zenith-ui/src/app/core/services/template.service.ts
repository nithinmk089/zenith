import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})

export class TemplateService {
  private apiUrl = 'https://localhost:7001/api/Templates';
  constructor(private http: HttpClient) { }
  getTemplates(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }
}