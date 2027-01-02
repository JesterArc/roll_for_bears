export interface SessionCreateRequestDto {
  name: string;
  tagline: string;
  isGeneratingNotes: boolean;
  notifyFriends: boolean;
  gameSystem: string;
  gameType: 'Campaign' | 'Oneshot';
  minimalPlayers: number;
  maximalPlayers: number;
  gameLanguage: string;
  gameDescription: string;
  nextSessionDate: string | null;
  playerRole: 'Gamemaster' | 'Player';
}
