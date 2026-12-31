export interface PlayerReviewDto {
  starScore: number;
  reviewerUuid: string;
  reviewerUsername: string;
  profilePicture: string | null;
  reviewText: string;
  title: string;
  revieweeUuid: string;
  revieweeUsername: string;
}
