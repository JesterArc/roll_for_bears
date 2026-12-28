import { Component, ElementRef, inject, ViewChild } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { SessionDto } from '../../shared/dtos/SessionDto';
import { Router } from '@angular/router';
import { SessionRole } from '../../shared/dtos/session-player.dto';
import { SessionInfo } from '../../shared/session-info/session-info';
import { SessionsService } from '../../Services/SessionsService';
import { ChangeDetectorRef } from '@angular/core';
import { SessionCard } from '../../shared/session-card/session-card';
import { SessionMapper } from '../../shared/mappers/sessionMapper';
import { Subscription } from 'rxjs';

@Component({
  imports: [NavBar, SessionInfo, SessionCard],
  selector: 'app-sessions',
  styleUrl: './sessions.css',
  templateUrl: './sessions.html',
})
export class Sessions {
  private readonly cdr = inject(ChangeDetectorRef);

  selectedSession: SessionDto | null = null;
  private detailsRequest?: Subscription;

  @ViewChild('sessionDialog')
  sessionDialog!: ElementRef<HTMLDialogElement>;

  recomendations: SessionDto[] = [];

  otherSessions: SessionDto[] = [];

  constructor(private router: Router, private _sessionsService: SessionsService) { }

  sendRequest(role: SessionRole): void {
    if (!this.selectedSession) {
      return;
    }

    console.log('Session:', this.selectedSession.id, 'Role:', role);
  }

  openSessionInfo(session: SessionDto): void {
    this.detailsRequest?.unsubscribe();

    this.detailsRequest = this._sessionsService.getSession(session.id).subscribe({
      next: details => {
        this.selectedSession = SessionMapper.toSessionDetailsDto(details);
        this.cdr.detectChanges();
        this.sessionDialog.nativeElement.showModal();
      }, error: error => {
        console.error("couldnt load session details: ", error);
      }
    })
  }

  closeSessionInfo(): void {
    this.sessionDialog.nativeElement.close();
  }

  onSessionDialogClosed(): void {
    this.selectedSession = null;
  }

  goToYourSessions(): void {
    this.router.navigate(['/your-sessions']);
  }

  goToCreateSession(): void {
    this.router.navigate(['/create-session']);
  }

  loadPage(page: number): void {
    this._sessionsService.getSessions(page,10).subscribe({
      next: sessions => {
        this.otherSessions = sessions.map(SessionMapper.toSessionDto);
        this.cdr.markForCheck();
      },
    });
  }

  ngOnInit(): void {
    this.loadPage(1)
  }

  ngOnDestroy(): void {
    this.detailsRequest?.unsubscribe();
  }
}
