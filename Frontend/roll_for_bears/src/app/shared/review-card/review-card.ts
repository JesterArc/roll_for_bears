import { Component, Input } from '@angular/core';
import { SessionReviewDto } from '../dtos/session-review.dto';

@Component({
  imports: [],
  selector: 'app-review-card',
  styleUrl: './review-card.css',
  templateUrl: './review-card.html',
})
export class ReviewCard {
  @Input({required: true}) review!: SessionReviewDto;

  readonly stars = [1, 2, 3, 4, 5];


}
