import { ChangeDetectorRef, Component, ElementRef, inject, ViewChild } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { Location } from '@angular/common';
import { SessionInfo } from '../../shared/session-info/session-info';
import { SessionDto } from '../../shared/dtos/SessionDto';
import { SessionPlayerDto, SessionRole } from '../../shared/dtos/session-player.dto';
import { SessionPlayer } from './session-player/session-player';
import { SessionReviewDto } from '../../shared/dtos/session-review.dto';
import { ReviewCard } from '../../shared/review-card/review-card';
import { ActivatedRoute } from '@angular/router';
import { SessionsService } from '../../Services/SessionsService';
import { Subscription } from 'rxjs';
import { SessionMapper } from '../../shared/mappers/sessionMapper';
import { ReviewForm } from '../../shared/review-form/review-form';

@Component({
  imports: [NavBar, SessionInfo, SessionPlayer, ReviewCard, ReviewForm],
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
  reviews: SessionReviewDto[] = [];
  @ViewChild('reviewDialog')
  private reviewDialog!: ElementRef<HTMLDialogElement>;
  protected selectedPlayer: SessionPlayerDto | null = null;

  sendJoinRequest(role: SessionRole): void {
    console.log('Session:', this.session, 'Role:', role);
  }

  constructor(private location: Location) {}

  goBack(): void {
    this.location.back();
  }

  reviewPlayer(playerId: string): void {
    const player = this.session?.players?.find((player) => player.id === playerId);

    if (!player) {
      return;
    }

    this.selectedPlayer = player;
    this.cdr.markForCheck();
    this.reviewDialog.nativeElement.showModal();
  }

  ngOnInit() {
    const sessionId = this.route.snapshot.paramMap.get('sessionId');

    if (!sessionId) {
      this.loading = false;
      return;
    }

    this.subscriptions.add(
      this._sessionService.getSession(sessionId).subscribe({
        next: (session) => {
          this.session = SessionMapper.toSessionDetailsDto(session);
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

  ngOnDestroy() {
    this.subscriptions.unsubscribe();
  }
}
