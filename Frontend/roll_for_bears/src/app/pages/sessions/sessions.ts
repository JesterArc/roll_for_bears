import { Component, ElementRef, inject, ViewChild } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { SessionDto } from '../../shared/dtos/sessoion.dto';
import { Router } from '@angular/router';
import { SessionRole } from '../../shared/dtos/session-player.dto';
import { SessionInfo } from '../../shared/session-info/session-info';
import { SessionsService } from '../../Services/SessionsService';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  imports: [NavBar, SessionInfo],
  selector: 'app-sessions',
  styleUrl: './sessions.css',
  templateUrl: './sessions.html',
})
export class Sessions {
  private readonly cdr = inject(ChangeDetectorRef);

  selectedSession: SessionDto | null = null;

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
    this.selectedSession = session;
    this.sessionDialog.nativeElement.showModal();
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
        const list = sessions.map(session => ({
          id: session.uuid,
          name: session.name,
          gameMode: session.gameType,
          description: session.tagline ?? '',
          playerSlots: `${session.numberOfPlayers}/${session.maximalPlayers}`,
          language: session.gameLanguage,
          date: session.nextSessionDate ?? '-',
          gameSystem: session.gameSystem
        }));

        this.otherSessions = list;
        this.cdr.markForCheck();
      },
    });
  }

  ngOnInit(): void {
    this.loadPage(1)
  }
}
