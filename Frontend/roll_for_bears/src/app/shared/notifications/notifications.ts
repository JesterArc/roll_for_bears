import { Component, ElementRef, inject, signal } from '@angular/core';
import { FriendDto } from '../dtos/FriendDto';
import { FriendService } from '../../Services/FriendService';
import { Observable } from 'rxjs';

@Component({
  imports: [],
  selector: 'app-notifications',
  styleUrl: './notifications.css',
  templateUrl: './notifications.html',
  host: {
    '(document:click)': 'onOpen($event)'
  }
})
export class Notifications {
  private readonly host = inject(ElementRef<HTMLElement>);
  protected isOpen = false;
  protected readonly notifications = signal<FriendDto[]>([]);
  private readonly _friendsService = inject(FriendService);
  private readonly activeRequests = new Set<string>();

  protected onOpen(event: MouseEvent): void {
    if (!this.isOpen) {
      return;
    }

    const clickedElements = event.composedPath();
    const notificationsElement = this.host.nativeElement;

    if (clickedElements.includes(notificationsElement)) {
      return;
    }

    this.isOpen = false;
  }

  private loadFriendRequests(): void {
    this._friendsService.getFriendRequests().subscribe({
      next: result => {
        this.notifications.set(result.incoming);
      }, error: err => {
        console.log('Could not get friend requests: ',err);
      }
    })
  }

  protected toggleNotifications(): void {
    this.isOpen = !this.isOpen;

    if (this.isOpen) {
      this.loadFriendRequests();
    }
  }

  protected respondToNotification(friendUuid: string, action: "accept" | "reject" ): void {
    if (this.activeRequests.has(friendUuid)) {
      return;
    }

    this.activeRequests.add(friendUuid);

    let request: Observable<string>;

    if (action === "accept") {
      request = this._friendsService.acceptFriendRequest(friendUuid);
    } else {
      request = this._friendsService.rejectFriendRequest(friendUuid);
    }

    request.subscribe({
      next: result => {
        this.activeRequests.delete(friendUuid);

        const currentNotifications = this.notifications();

        const remaining = currentNotifications.filter(notification => {
          return notification.uuid !== friendUuid;
        });

        this.notifications.set(remaining);

        if (action === 'accept') {
          this._friendsService.notifyFriendsChange();
        }
      }, error: err => {
        this.activeRequests.delete(friendUuid);
        console.log('Could not process request: ', err);
      }
    })
  }
}
