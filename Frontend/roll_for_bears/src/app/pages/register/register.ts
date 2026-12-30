import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Location } from '@angular/common';
import { AuthenticationService } from '../../Services/AuthenticationService';
import { Router } from '@angular/router';


@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-register',
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register {
  private _location = inject(Location);
  private readonly _authenticationService = inject(AuthenticationService);
  private readonly _router = inject(Router);
  protected readonly registerError = signal('');

  registerForm = new FormGroup({
    username: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(3),
        Validators.maxLength(20),
        Validators.pattern(/\S/),
      ]
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.email,
      ]
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(15),
        Validators.maxLength(128),
        this.validatePassword

      ]
    }),
    repeatPassword: new FormControl('', {nonNullable: true, validators: [Validators.required]})
  });

  passwordDoNotMatch(): boolean {
    const password = this.registerForm.controls.password.value;
    const repeatPassword = this.registerForm.controls.repeatPassword.value;

    return password !== repeatPassword;
  }

  onSubmit() {
    this.registerError.set('');
    if (this.registerForm.invalid || this.passwordDoNotMatch()) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const username = this.registerForm.controls.username.value;
    const password = this.registerForm.controls.password.value;
    const email = this.registerForm.controls.email.value;

    this._authenticationService.register({
      username,
      email,
      password
    }).subscribe({
      next: (result) => {this._router.navigate(['/login'])},
      error: (error) => {
        const message = error.message;

        if (error.status === 0){
          this.registerError.set('Could not connect to the server.');
        } else if (message === 'Email already exists' ||
          message === 'Email already exists' ||
          message === 'Invalid password') {
          this.registerError.set(message);
        } else {
          this.registerError.set('Registration failed, please try again later');
        }
      }
    })
  }

  goBack(): void {
    this._location.back();
  }

  private validatePassword(control: AbstractControl): ValidationErrors | null {
    const password: string = control.value;
    let currentPattern = /[A-Z]/;
    if (!password) {
      return null;
    }

    if (!currentPattern.test(password)) {
      return { missingUppercase: true };
    }

    currentPattern = /[a-z]/;
    if (!currentPattern.test(password)) {
      return { missingLowercase: true };
    }

    currentPattern = /[0-9]/;
    if (!currentPattern.test(password)) {
      return { missingNumber: true };
    }

    currentPattern = /[#?!@$_%^&*()-]/;
    if (!currentPattern.test(password)) {
      return { missingSpecialChar: true };
    }

    currentPattern = /[\/\\]/;
    if (currentPattern.test(password)) {
      return { forbiddenSlash: true };
    }

    return null;
  }


}

