import { Component, HostListener, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../security/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  private authService = inject(AuthService);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  pin: string = '';
  isLoading: boolean = false;

  keypadNumbers: number[] = [1, 2, 3, 4, 5, 6, 7, 8, 9];

  appendNumber(num: number) {
    if (this.pin.length < 6) {
      this.pin += num.toString();
    }
  }

  appendZero() {
    if (this.pin.length < 6) {
      this.pin += '0';
    }
  }

  deleteNumber() {
    if (this.pin.length > 0) {
      this.pin = this.pin.slice(0, -1);
    }
  }

  login() {
    if (this.pin.length < 4) {
      this.toastr.warning('El PIN debe tener al menos 4 dígitos', 'PIN Incompleto');
      return;
    }

    this.isLoading = true;

    this.authService.login(this.pin).subscribe({
      next: (response) => {
        this.toastr.success(`Bienvenido(a), ${response.name}`, 'Acceso Concedido');

       if (response.role === 'Chef') {
          this.router.navigate(['/kitchen']);
        } else if (response.role === 'Barman') {
          this.router.navigate(['/bar']);
        } else if (response.role === 'Cashier') {
          this.router.navigate(['/cash']);
        } else {
          this.router.navigate(['/tables']);
        }
      },
      error: (err) => {
        console.error(err);
        this.toastr.error('PIN incorrecto o acceso denegado', 'Acceso Denegado ❌');
        this.pin = '';
        this.isLoading = false;
      }
    });
  }

  get pinDots(): number[] {
    return Array(6).fill(0);
  }

  @HostListener('window:keydown', ['$event'])
  handleKeyboardEvent(event: KeyboardEvent) {
    if (this.isLoading) return;

    if (event.key >= '1' && event.key <= '9') {
      this.appendNumber(parseInt(event.key));
    } else if (event.key === '0') {
      this.appendZero();
    } else if (event.key === 'Backspace' || event.key === 'Delete') {
      this.deleteNumber();
    } else if (event.key === 'Enter') {
      if (this.pin.length >= 4) {
        this.login();
      }
    }
  }


}
