import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { FriendDto } from '../../shared/dtos/FriendDto';
import { FriendsList } from './friends-list/friends-list';
import { SessionDto } from '../../shared/dtos/SessionDto';
import { SessionCard } from '../../shared/session-card/session-card';
import { SessionsService } from '../../Services/SessionsService';
import { AuthenticationService } from '../../Services/AuthenticationService';
import { Subscription } from 'rxjs';
import { SessionMapper } from '../../shared/mappers/sessionMapper';
import { SessionReviewDto } from '../../shared/dtos/session-review.dto';
import { ReviewCard } from '../../shared/review-card/review-card';
import { RouterLink } from '@angular/router';
import { FriendService } from '../../Services/FriendService';

@Component({
  imports: [NavBar, FriendsList, SessionCard, ReviewCard, RouterLink],
  selector: 'app-profile',
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class Profile {
  readonly tabs: string[] = ['Sessions', 'Reviews', 'Creations', 'NPCs'];
  protected activeTab: string = 'Sessions';
  private readonly _sessionService = inject(SessionsService);
  private readonly _authenticationService = inject(AuthenticationService);
  private readonly subscriptions = new Subscription();
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly _friendsService = inject(FriendService);

  protected username: string = '';

  protected friends: FriendDto[] = [];
  protected loadingFriends: boolean = false;
  protected friendsError: boolean = false;


  protected reviews: SessionReviewDto[] = [
    {
      id: '1',
      reviewer_id: '1',
      reviewer_name: 'Olo1',
      rating: 5,
      review_title: 'Amazing Game Master',
      review_content: 'Great storytelling and fantastic atmosphere.',
    },
    {
      id: '2',
      reviewer_id: '2',
      reviewer_name: 'Smok2',
      rating: 4,
      review_title: 'Really good session',
      review_content: 'Interesting characters and a well-prepared adventure.',
    },
  ];

  protected sessions: SessionDto[] = [];
  protected loadingSessions = false;
  protected sessionsError = false;

  ngOnInit(): void {
    this.subscriptions.add(
      this._friendsService.friendsChangedPublic.subscribe({
        next: () => {
          this.loadFriends();
        }
      })
    );
    this.subscriptions.add(
      this._authenticationService.currentUser.subscribe((user) => {
        if (!user) {
          return;
        }

        this.username = user.username;
        this.cdr.markForCheck();

        if (!this.loadingSessions) {
          this.loadUserSessions(user.uuid);
        }

        if (!this.loadingFriends) {
          this.loadFriends();
        }
      })
    );
  }

  private loadUserSessions(userUuid: string): void {
    this.loadingSessions = true;
    this.sessionsError = false;
    this.cdr.markForCheck();

    this.subscriptions.add(
      this._sessionService.getUserSessions(userUuid).subscribe({
        next: (result) => {
          this.sessions = result.map(SessionMapper.toSessionDto);
          this.loadingSessions = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.sessionsError = true;
          this.loadingSessions = false;
          this.cdr.markForCheck();
        },
      }),
    );
  }

  private loadFriends(): void {
    this.loadingFriends = true;
    this.friendsError = false;
    this.cdr.markForCheck();

    this.subscriptions.add(
      this._friendsService.getFriends().subscribe({
        next: (result) => {
          this.friends = result.friendList;
          this.loadingFriends = false;
          this.cdr.markForCheck();
        }, error: error => {
          this.friendsError = true;
          this.loadingFriends = false;
          this.cdr.markForCheck();
        }
      })
    )
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }
}
