import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7001/api/Auth';
  
  private authState = new BehaviorSubject<boolean>(this.hasToken());

  constructor(private http: HttpClient, private router: Router) { }

  public isAuthenticated(): Observable<boolean> {
    return this.authState.asObservable();
  }

  register(userDetails: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, userDetails).pipe(
      tap((response: any) => {
        if (response && response.token) {
          this.setSession(response.token);
          this.authState.next(true);
        }
      })
    );
  }

  login(credentials: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials).pipe(
      tap((response: any) => {
        if (response && response.token) {
          this.setSession(response.token);
          this.authState.next(true);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('jwt_token');
    this.authState.next(false);
    this.router.navigate(['/auth/login']);
  }

  private setSession(token: string): void {
    localStorage.setItem('jwt_token', token);
  }
  
  private hasToken(): boolean {
    return !!localStorage.getItem('jwt_token');
  }

  public getToken(): string | null {
    return localStorage.getItem('jwt_token');
  }
}