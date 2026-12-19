import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NavBar } from '../../../shared/nav-bar/nav-bar';
import { Location } from '@angular/common';
import { RpgContentService } from '../../../Services/RpgContentService';
import { ChooseGameSystemDto } from '../../../shared/dtos/ChooseGameSystemDto';

@Component({
  imports: [NavBar],
  selector: 'app-choose-game-system',
  styleUrl: './choose-game-system.css',
  templateUrl: './choose-game-system.html',
})
export class ChooseGameSystem {
  private readonly location = inject(Location);
  private readonly router = inject(Router);
  private readonly _rpgContentService = inject(RpgContentService);
  private readonly cdr = inject(ChangeDetectorRef);

  protected gameSystems: ChooseGameSystemDto[] = [];

  protected selectedGameSystem: ChooseGameSystemDto | null = null;

  protected selectGameSystem(system: ChooseGameSystemDto): void {
    this.selectedGameSystem = system;
  }

  protected returnToForm(): void {
    if (!this.selectedGameSystem) {
      return;
    }

    const stateForm = this.location.getState() as { currentForm?: unknown }

    void this.router.navigate(['/create-session'], {
      state: {
        currentForm: stateForm?.currentForm,
        gameSystemLabel: this.selectedGameSystem.name,
      }
    });
  }

  goBack(): void {
    this.location.back();
  }

  ngOnInit() {
    this._rpgContentService.getGameSystems().subscribe({
      next: systems => {
        this.gameSystems = systems;
        this.cdr.markForCheck();
      },
      error: err => {
        console.log("Could not get game system from server", err);
      }
    })
  }
}
