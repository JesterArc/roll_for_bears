import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { Location } from '@angular/common';
import { SessionInfo } from '../../shared/session-info/session-info';
import { SessionDto } from '../../shared/dtos/SessionDto';
import { SessionPlayerDto, SessionRole } from '../../shared/dtos/session-player.dto';
import { SessionPlayer } from './session-player/session-player';
import { SessionReviewDto } from '../../shared/dtos/session-review.dto';
import { SessionReview } from './session-review/session-review';
import { ActivatedRoute } from '@angular/router';
import { SessionsService } from '../../Services/SessionsService';
import { Subscription } from 'rxjs';

@Component({
  imports: [NavBar, SessionInfo, SessionPlayer, SessionReview],
  selector: 'app-session-details',
  styleUrl: './session-details.css',
  templateUrl: './session-details.html',
})
export class SessionDetails {
  private readonly route = inject(ActivatedRoute);
  private readonly _sessionService = inject(SessionsService);
  private subscriptions = new Subscription();
  protected loading = true;
  private readonly cdr = inject(ChangeDetectorRef);
  session: SessionDto | null = null;

  // TODO: podpiac do backendu recenzje
  reviews: SessionReviewDto[] = [];


  sendJoinRequest(role: SessionRole): void {
    console.log('Session:', this.session, 'Role:', role);
  }

  constructor(private location: Location) {}

  goBack(): void {
    this.location.back();
  }

  reviewPlayer(playerId: string): void {
    console.log('player:', playerId);
  }

  ngOnInit() {
    const sessionId = this.route.snapshot.paramMap.get('sessionId');

    if (!sessionId) {
      this.loading = false;
      return;
    }

    this.subscriptions.add(
      this._sessionService.getSession(sessionId).subscribe({
        next: session => {
          const players: SessionPlayerDto[] = session.players.map(player => ({
            id: player.username, // tymczasowo
            name: player.username,
            role: player.role === 'Gamemaster' ? 'GM' : 'Player',
            is_owner: player.username === session.ownerUsername
          }));

          this.session = {
            id: session.uuid,
            name: session.name,
            gameSystem: session.gameSystem,
            gameMode: session.gameType,
            creatorRole: players.find(player => player.is_owner)?.role ?? undefined,
            description: session.sessionDescription,
            playerSlots: `${session.minimalPlayers}–${session.maximalPlayers}`,
            language: session.gameLanguage,
            date: session.nextSessionDate ?? '–',
            players: players
          };

          this.loading = false;
          this.cdr.markForCheck();
        }, error: () => {
          this.loading = false;
          this.cdr.markForCheck();
        }
      }));
  }

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }
}
