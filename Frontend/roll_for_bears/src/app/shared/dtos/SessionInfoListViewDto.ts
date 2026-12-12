export interface SessionInfoListViewDto {
  uuid: string;
  name: string;
  tagline: string | null;
  gameSystem: string;
  gameType: string;
  numberOfPlayers: number;
  maximalPlayers: number;
  gameLanguage: string;
  nextSessionDate: string | null;
  lastUpdatedAt: string;
}
