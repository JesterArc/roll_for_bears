import { Component, Input } from '@angular/core';
import { SessionDto } from '../dtos/SessionDto';

@Component({
  imports: [],
  selector: 'app-session-card',
  styleUrl: './session-card.css',
  templateUrl: './session-card.html',
})
export class SessionCard {
  @Input({ required: true }) session!: SessionDto;
}
