import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Subject } from 'rxjs';
import { FriendsListDto } from '../shared/dtos/FriendsListDto';
import { FriendRequestsDto } from '../shared/dtos/FriendRequestsDto';

@Injectable({
  providedIn: 'root'
})
export class FriendService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5204/api/friends';
  private readonly friendsChanged = new Subject<void>();
  public readonly friendsChangedPublic = this.friendsChanged.asObservable();

  public getFriends(): Observable<FriendsListDto> {
    return this.http.get<FriendsListDto>(this.apiUrl);
  }

  public sendFriendRequestByUsername(username: string): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/username/${username}`, { responseType: 'text' });
  }

  public getFriendRequests(): Observable<FriendRequestsDto> {
    return this.http.get<FriendRequestsDto>(`${this.apiUrl}/requests`);
  }

  public acceptFriendRequest(friendUuid: string): Observable<string> {
    return this.http.post<string>(`${this.apiUrl}/accept/${friendUuid}`, { responseType: 'text' });
  }

  public rejectFriendRequest(friendUuid: string): Observable<string> {
    return this.http.delete(`${this.apiUrl}/reject/${friendUuid}`, { responseType: 'text', });
  }

  public removeFriend(friendUuid: string): Observable<string>{
    return this.http.delete(`${this.apiUrl}/remove/${friendUuid}`, { responseType: 'text' });
  }

  public notifyFriendsChange(): void {
    this.friendsChanged.next();
  }
}
