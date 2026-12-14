export interface SessionPlayerInfoDto {
  username: string;
  role: string;
}

export interface SessionJoinRequestInfoDto {
  username: string;
  role: string;
}

export interface SessionInfoSpecificDto {
  uuid: string;
  name: string;
  tagline: string | null;
  isGeneratingNotes: boolean;
  gameSystem: string;
  gameType: string;
  minimalPlayers: number;
  maximalPlayers: number;
  gameLanguage: string;
  ownerUsername: string;
  sessionDescription: string;
  nextSessionDate: string | null;
  createdAt: string;
  lastUpdatedAt: string;
  players: SessionPlayerInfoDto[];
  joinRequests: SessionJoinRequestInfoDto[];
}
