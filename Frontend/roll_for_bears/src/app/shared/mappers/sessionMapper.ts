import { SessionDto } from '../dtos/SessionDto';
import { SessionInfoListViewDto } from '../dtos/SessionInfoListViewDto';
import { SessionInfoSpecificDto } from '../dtos/SessionInfoSpecificDto';
import { SessionPlayerDto } from '../dtos/session-player.dto';

export class SessionMapper {
  static toSessionDto(session: SessionInfoListViewDto | SessionInfoSpecificDto): SessionDto {
    let playerCount: number;

    if ('numberOfPlayers' in session) {
      playerCount = session.numberOfPlayers;
    } else {
      playerCount = session.players.length;
    }

    return {
      id: session.uuid,
      name: session.name,
      gameMode: session.gameType,
      description: session.tagline ?? '',
      playerSlots: `${playerCount}/${session.maximalPlayers}`,
      language: session.gameLanguage,
      date: session.nextSessionDate ?? '-',
      gameSystem: session.gameSystem
    };
  }

  static toSessionDetailsDto(session: SessionInfoSpecificDto): SessionDto {
    const players: SessionPlayerDto[] = session.players.map(player => ({
      id: player.userUuid,
      name: player.username,
      role: player.role === "Gamemaster" ? "GM" : 'Player',
      is_owner: player.username === session.ownerUsername,
    }));

    const owner = players.find(player => player.is_owner);

    return {
      id: session.uuid,
      name: session.name,
      gameMode: session.gameType,
      description: session.sessionDescription,
      playerSlots: `${session.minimalPlayers}–${session.maximalPlayers}`,
      language: session.gameLanguage,
      date: session.nextSessionDate ?? '-',
      gameSystem: session.gameSystem,
      creatorRole: owner?.role ?? null,
      players: players
    }
  }
}
