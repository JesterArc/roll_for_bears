import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ChooseGameSystemDto } from '../shared/dtos/ChooseGameSystemDto';

@Injectable({
  providedIn: 'root'
})
export class RpgContentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5204/api/RpgContent'

  public getGameSystems(): Observable<ChooseGameSystemDto[]> {
    return this.http.get<ChooseGameSystemDto[]>(`${this.apiUrl}/game-systems`)
  }
}
