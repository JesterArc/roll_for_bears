import { Component, EventEmitter, inject, Input, Output } from '@angular/core';
import { SessionPlayerDto } from '../../../shared/dtos/session-player.dto';
import { AuthenticationService } from '../../../Services/AuthenticationService';

@Component({
  imports: [],
  selector: 'app-session-player',
  styleUrl: './session-player.css',
  templateUrl: './session-player.html',
})
export class SessionPlayer {
  private readonly _authenticationService = inject(AuthenticationService);
  @Input({required: true}) player!: SessionPlayerDto;

  @Output() reviewRequested = new EventEmitter<string>();

  reviewPlayer(): void {
    this.reviewRequested.emit(this.player.id)
  }
}
