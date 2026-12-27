import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { Location } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { SessionDto } from '../../shared/dtos/SessionDto'
import { SessionsService } from '../../Services/SessionsService';
import { AuthenticationService } from '../../Services/AuthenticationService';
import { Subscription } from 'rxjs';
import { SessionCard } from '../../shared/session-card/session-card';
import { SessionMapper } from '../../shared/mappers/sessionMapper';


@Component({
  imports: [NavBar, RouterLink, SessionCard],
  selector: 'app-your-sessions',
  styleUrl: './your-sessions.css',
  templateUrl: './your-sessions.html',
})
export class YourSessions {
  sessions: SessionDto[] = [];
  private readonly _sessionService = inject(SessionsService);
  private readonly _authenticationService = inject(AuthenticationService);
  private readonly subscriptions = new Subscription();
  private readonly cdr = inject(ChangeDetectorRef);
  public loading = false;

  constructor(
    private location: Location,
    private router: Router,
  ) {}

  goBack(): void {
    this.location.back();
  }

  goToVtt(sessionId: string): void {
    this.router.navigate(['/vtt', sessionId]);
  }

  ngOnInit(): void {
    this.subscriptions.add(
      this._authenticationService.currentUser.subscribe((user) => {
        if (!user || this.loading) {
          return;
        }

        this.loading = true;
        this.loadUserSessions(user.uuid);
      }),
    );
  }

  private loadUserSessions(userUuid: string) {
    this.subscriptions.add(
      this._sessionService.getUserSessions(userUuid).subscribe({
        next: (sessions) => {
          this.sessions = sessions.map(SessionMapper.toSessionDto);
          this.loading = false;
          this.cdr.markForCheck();
        },
        error: () => {
          this.loading = false;
          this.cdr.markForCheck();
        },
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }
}
