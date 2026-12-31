import { PlayerReviewDto } from '../dtos/PlayerReviewDto';
import { SessionReviewDto } from '../dtos/session-review.dto';

export class ReviewMapper {

  static toReviewCard(review: PlayerReviewDto): SessionReviewDto {
    return {
      reviewer_id: review.reviewerUuid,
      reviewer_name: review.reviewerUsername,
      rating: review.starScore,
      review_title: review.title,
      review_content: review.reviewText
    }
  }
}
