import { FriendDto } from './FriendDto';

export interface FriendRequestsDto {
  incoming: FriendDto[];
  outgoing: FriendDto[];
}
