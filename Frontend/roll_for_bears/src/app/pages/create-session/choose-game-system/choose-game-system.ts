import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NavBar } from '../../../shared/nav-bar/nav-bar';
import { Location } from '@angular/common';

@Component({
  imports: [NavBar],
  selector: 'app-choose-game-system',
  styleUrl: './choose-game-system.css',
  templateUrl: './choose-game-system.html',
})
export class ChooseGameSystem {
  private readonly location = inject(Location);
  private readonly router = inject(Router);

  protected readonly gameSystems = [
    { systemKey: 'dnd', label: 'D&D 5e (2024 / 2014)'},
    { systemKey: 'pathfinder', label: 'Pathfinder 2e' },
  ]

  protected selectedGameSystem = 'dnd';

  protected selectGameSystem(systemKey: string): void {
    this.selectedGameSystem = systemKey;
  }

  protected returnToForm(): void {
    const system = this.gameSystems.find(
      (system) => system.systemKey === this.selectedGameSystem );

    const stateForm = this.location.getState() as { currentForm?: unknown }
    void this.router.navigate(['/create-session'], {
      state: {
        currentForm: stateForm?.currentForm,
        gameSystemLabel: system?.label ?? null,
      }
    });
  }

  goBack(): void {
    this.location.back();
  }
}
