import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { PlayerReviewDto } from '../shared/dtos/PlayerReviewDto';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ReviewService {
  private readonly apiUrl = 'http://localhost:5204/api/PlayerReviews';
  private readonly http = inject(HttpClient);

  public getReviewsOfUser(userUuid: string): Observable<PlayerReviewDto[]> {
    return this.http.get<PlayerReviewDto[]>(`${this.apiUrl}/about/${userUuid}`);
  }
}
