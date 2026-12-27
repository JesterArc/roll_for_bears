import { Component, Input } from '@angular/core';
import { FriendDto } from '../../../shared/dtos/FriendDto';

@Component({
  imports: [],
  selector: 'app-friends-list',
  styleUrl: './friends-list.css',
  templateUrl: './friends-list.html',
})
export class FriendsList {

  @Input() friends: FriendDto[] = [];

}
