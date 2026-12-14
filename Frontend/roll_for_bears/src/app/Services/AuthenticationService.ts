import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { request } from 'node:http';


export interface CurrentLoggedUser {
  uuid: string;
  username: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResult {
  uuid: string;
  username: string;
  accessToken: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthenticationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5204/api/users';
  private accesToken?: string;
  // notka na przyszlosc: behaviour subject po to zeby odswiezanie sie nie psulo i private zeby nie dalo sie zmienic
  private readonly currentUserPrivate = new BehaviorSubject<CurrentLoggedUser | null>(null);
  // notka na przyszlosc: i publiczne by moc odczytywac
  public readonly currentUser = this.currentUserPrivate.asObservable();

  register(request: RegisterRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/register`, request);
  }

  login(request: LoginRequest): Observable<LoginResult> {
    return this.http.post<LoginResult>(`${this.apiUrl}/login`, request,
        {
          withCredentials: true,
        }
    );
  }

  refresh(): Observable<LoginResult> {
    return this.http.post<LoginResult>(`${this.apiUrl}/refresh`,{},{
      withCredentials: true,
    });
  }

  restoreSession(): void {
    this.refresh().subscribe({
      next: (next) => {
        this.setSession(next)
      },
      error: ()=> {
        this.accesToken = undefined;
      }
    });
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/logout`, {},{
      withCredentials: true,
    })
  }

  getAccessToken() {
    return this.accesToken;
  }

  setAccessToken(accessToken: string) {
    this.accesToken = accessToken;
  }

  setSession(result: LoginResult): void {
    this.setAccessToken(result.accessToken);
    this.currentUserPrivate.next({
      uuid: result.uuid,
      username: result.username,
    });
  }

  getCurrentUser(): CurrentLoggedUser | null {
    return this.currentUserPrivate.getValue();
  }
}
