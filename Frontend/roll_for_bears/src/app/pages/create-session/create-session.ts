import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { NavBar } from '../../shared/nav-bar/nav-bar';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SessionPlayerDto, SessionRole } from '../../shared/dtos/session-player.dto';
import { Router } from '@angular/router';
import { SessionsService } from '../../Services/SessionsService';
import { formatDate, Location } from '@angular/common';
import { SessionCreateRequestDto } from '../../shared/dtos/SessionCreateRequestDDto';
import { AuthenticationService } from '../../Services/AuthenticationService';

type CreateSessionReturnState = {
  currentForm?: {
    form: ReturnType<CreateSession['sessionForm']['getRawValue']>;
    players: SessionPlayerDto[];
  };
  gameSystemLabel?: string;
};

@Component({
  imports: [NavBar, ReactiveFormsModule],
  selector: 'app-create-session',
  styleUrl: './create-session.css',
  templateUrl: './create-session.html',
})
export class CreateSession {
  private readonly _authenticationService = inject(AuthenticationService);
  private readonly _sessionService = inject(SessionsService);
  private readonly location = inject(Location);
  protected isSubmitting = false;
  protected submitError: string | null = null;
  private readonly cdr = inject(ChangeDetectorRef);
  gameModes = [
    'Campaign',
    'One-shot'
  ];

  players: SessionPlayerDto [] = []

  sessionForm = new FormGroup({
    session_name: new FormControl ('', {
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
        Validators.maxLength(100),
      ],
      nonNullable: true
    }),

    session_tagline: new FormControl ('', {
      validators: [
        Validators.maxLength(50),
      ],
      nonNullable: true
    }),

    generate_notes: new FormControl (false, {
      nonNullable: true
    }),

    notify_friends: new FormControl (false, {
      nonNullable: true
    }),

    game_system: new FormControl ('', {
      validators: [Validators.required],
      nonNullable: true
    }),

    game_type: new FormControl ('', {
      validators: [Validators.required],
      nonNullable: true
    }),

    language: new FormControl ('', {
      validators: [
        Validators.required,
        Validators.pattern(/\S/),
      ],
      nonNullable: true
    }),

    session_date: new FormControl<string | null>(null ),

    min_players: new FormControl<number | null> (null, {
      validators: [Validators.required, Validators.min(1)]
    }),

    max_players: new FormControl<number | null> (null, {
      validators: [Validators.required, Validators.min(1)]
    }),

    description: new FormControl ('')
  }, {
      validators: form => {
        const min = form.get('min_players');
        const max = form.get('max_players');

        if (!min?.valid || !max?.valid){
          return null;
        }
        return min.value > max.value ? {invalidMinMax: true} : null;
      }
  });

  constructor(private router: Router) {

  }

  changePlayerRole(playerId: string, role: SessionRole) {
    const player = this.players.find(p => p.id === playerId);

    if (!player) {
      return;
    }

    player.role = role;
  }

  cancelForm() {
    this.router.navigate(['/sessions']);
  }

  onSubmit() {
    if (this.isSubmitting) {
      return;
    }

    this.submitError = null;

    this.floorPlayerCount(this.sessionForm.controls.min_players);
    this.floorPlayerCount(this.sessionForm.controls.max_players);

    if (this.sessionForm.invalid) {
      this.sessionForm.markAllAsTouched();
      return;
    }

    const values = this.sessionForm.getRawValue();
    const owner = this.players.find(player => player.is_owner);

    if (!owner || values.min_players === null || values.max_players === null) {
      return;
    }

    const request: SessionCreateRequestDto = {
      name: values.session_name,
      tagline: values.session_tagline,
      isGeneratingNotes: values.generate_notes,
      notifyFriends: values.notify_friends,
      gameSystem: values.game_system,
      gameType: values.game_type === 'Campaign' ? 'Campaign' : 'Oneshot',
      minimalPlayers: values.min_players,
      maximalPlayers: values.max_players,
      gameLanguage: values.language,
      gameDescription: values.description ?? '',
      nextSessionDate: values.session_date ? formatDate(values.session_date, 'dd/MM/yyyy HH:mm:ss','en-US') + ' +00:00': null,
      playerRole: owner.role === 'GM' ? 'Gamemaster' : 'Player',
    };


    this.isSubmitting = true;

    this._sessionService.createSession(request).subscribe({
      next: (sessionUuid) => {
        this.router.navigate(['/session-details', sessionUuid]);
      },
      error: (error) => {
        this.isSubmitting = false;
        this.submitError = "Could not create session, please try again";
        this.cdr.markForCheck();
        console.log("Could not create session: ", error);
      }
    })
  }

  protected openGameSystemChoice(): void {
    const sessionDraft = {
      form: this.sessionForm.getRawValue(),
      players: this.players
    };

    void this.router.navigate(['/create-session', 'game-system'], {
      state: {
        currentForm: sessionDraft || null
      }
    });
  }

  ngOnInit() {
    const state = this.location.getState() as CreateSessionReturnState;
    const draft = state?.currentForm;

    if (draft) {
      this.sessionForm.patchValue(draft.form);
    }

    if (state?.gameSystemLabel) {
      this.sessionForm.controls.game_system.setValue(state.gameSystemLabel);
    }

    const user = this._authenticationService.getCurrentUser();

    if (user) {
      const savedRole = draft?.players.find(player => player.id === user.uuid)?.role;

      this.players = [{
        id: user.uuid,
        name: user.username,
        role: savedRole ?? 'GM',
        is_owner: true,
      }];
    }
  }

  editSessionName(input: HTMLInputElement) {
    input.focus();
    input.select();
  }

  protected floorPlayerCount(control: FormControl) {
    const value = control.value;

    if (value != null && !Number.isInteger(value)) {
      control.setValue(Math.floor(value));
    }
  }
}
