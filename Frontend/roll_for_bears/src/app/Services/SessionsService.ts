import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SessionInfoListViewDto } from '../shared/dtos/SessionInfoListViewDto';
import { SessionCreateRequestDto } from '../shared/dtos/SessionCreateRequestDDto';
import { SessionInfo } from '../shared/session-info/session-info';
import { SessionInfoSpecificDto } from '../shared/dtos/SessionInfoSpecificDto';
import { SessionRole } from '../shared/dtos/session-player.dto';

@Injectable({
  providedIn: 'root'
})
export class SessionsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5204/api/sessions';

  createSession(request: SessionCreateRequestDto): Observable<string> {
    return this.http.post<string>(this.apiUrl, request);
  }

  getSessions(page = 1, pageSize = 10) {
    return this.http.get<SessionInfoListViewDto[]>(this.apiUrl, {
      params: { page: page, pageSize: pageSize }
    });
  }

  getSession(sessionId: string): Observable<SessionInfoSpecificDto> {
    return this.http.get<SessionInfoSpecificDto>(`${this.apiUrl}/${sessionId}`);
  }

  getUserSessions(page = 1, pageSize = 10): Observable<SessionInfoSpecificDto[]> {
    return this.http.get<SessionInfoSpecificDto[]>(`${this.apiUrl}/users`, {
      params: { page: page, pageSize: pageSize }
    })
  }

  joinSession(sessionId: string, userRole: SessionRole): Observable<string>{
    let role: string = userRole;
    if (userRole === "GM") {
      role = "Gamemaster";
    }
    return this.http.post<string>(`${this.apiUrl}/${sessionId}/join`, { role });
  }
}
