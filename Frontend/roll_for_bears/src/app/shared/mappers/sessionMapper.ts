import { SessionDto } from '../dtos/SessionDto';
import { SessionInfoListViewDto } from '../dtos/SessionInfoListViewDto';
import { SessionInfoSpecificDto } from '../dtos/SessionInfoSpecificDto';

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
}
