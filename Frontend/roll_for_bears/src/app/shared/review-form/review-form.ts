import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ReviewFormDto } from '../dtos/ReviewFormDto';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-review-form',
  styleUrl: './review-form.css',
  templateUrl: './review-form.html',
})
export class ReviewForm {
  @Input({ required: true }) reviewedUser!: string;
  @Output() reviewSubmitted =  new EventEmitter<ReviewFormDto>();

  readonly stars = [1,2,3,4,5];

  protected reviewForm: FormGroup = new FormGroup({
    starScore: new FormControl(0, {
      nonNullable: true,
      validators: [
        Validators.min(1),
        Validators.max(5)],
    }),

    title: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(30)],
    }),

    reviewText: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(500)
      ]
    })
  });

  protected onSubmit() {
    if (this.reviewForm.invalid) {
      this.reviewForm.markAllAsTouched();
      return;
    }

    const review = this.reviewForm.getRawValue();

    this.reviewSubmitted.emit(review);
  }
}
