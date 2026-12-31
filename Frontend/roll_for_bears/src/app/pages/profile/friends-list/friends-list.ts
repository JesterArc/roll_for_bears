import { ChangeDetectorRef, Component, inject, Input } from '@angular/core';
import { FriendDto } from '../../../shared/dtos/FriendDto';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { FriendService } from '../../../Services/FriendService';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-friends-list',
  styleUrl: './friends-list.css',
  templateUrl: './friends-list.html',
})
export class FriendsList {
  @Input() friends: FriendDto[] = [];
  protected addFriendFormOpen: boolean = false;
  protected readonly _friendsService = inject(FriendService);
  protected sendingRequest: boolean = false;
  protected requestError: string = '';
  private readonly cdr = inject(ChangeDetectorRef);
  protected readonly removingFriend = new Set<string>();

  protected friendUsername = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      Validators.maxLength(20),
      Validators.minLength(3),
      Validators.pattern(/^\S.*\S$/),
    ],
  });

  protected toggleAddFriendForm(): void {
    this.addFriendFormOpen = !this.addFriendFormOpen;

    if (!this.addFriendFormOpen) {
      this.friendUsername.reset()
      this.requestError = '';
    }
  }

  protected sendFriendRequest(): void {
    if (this.friendUsername.invalid || this.sendingRequest) {
      return;
    }

    this.sendingRequest = true;
    this.requestError = '';

    const username = this.friendUsername.value;

    this._friendsService.sendFriendRequestByUsername(username).subscribe({
      next: (result) => {
        this.sendingRequest = false;
        this.toggleAddFriendForm();
        this.cdr.markForCheck();
      }, error: err => {
        this.sendingRequest = false;

        switch (err.status) {
          case 404:
            this.requestError = 'User not found';
            break;
          case 400:
            this.requestError = 'Already friends or request pending';
            break;
          default:
            this.requestError = 'Could not send friend request';
        }

        this.cdr.markForCheck();
      }
    })
  }

  protected removeFriend(friendUuid: string): void {
    if (this.removingFriend.has(friendUuid)) {
      return;
    }

    this.removingFriend.add(friendUuid);

    this._friendsService.removeFriend(friendUuid).subscribe({
      next: (result) => {
        this._friendsService.notifyFriendsChange();
        this.removingFriend.delete(friendUuid);
        this.cdr.markForCheck();
      }, error: err => {
        this.removingFriend.delete(friendUuid);
        console.log("Failed to remove friend", err);
        this.cdr.markForCheck();
      }
    })
  }
}
