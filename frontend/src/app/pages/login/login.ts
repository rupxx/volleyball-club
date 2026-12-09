import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [MatFormFieldModule, MatInputModule, MatButtonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginComponent {
  private authService = inject(AuthService);
  private router      = inject(Router);

  public username: string = '';
  public password: string = '';
  public hint: string     = '';
  public isRegister: boolean = false;

  public login() {
    this.authService.login(this.username, this.password).subscribe({
      next: () => {
        this.router.navigate(['dashboard']);
      },
      error: () => {
        this.hint = 'Invalid credentials!';
      }
    });
  }

  public email: string = '';
  public register() {
    this.authService.register(this.username, this.email, this.password).subscribe({
      next: () => this.login(),
      error: () => { this.hint = 'Registration failed.'; }
    });
  }

  public submit() {
    this.hint = '';
    if (this.isRegister) {
      this.register();
    } else {
      this.login();
    }
  }
}
