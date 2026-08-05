import { Component, inject, OnInit } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { UserService } from '../../services/user.service';
import { RegisterRequest, UserDTO } from '../../models/api-models';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from "../shared/header/header.component";

@Component({
  selector: 'app-users',
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './users.component.html',
  styleUrl: './users.component.css',
})
export class UsersComponent implements OnInit {
  private userService = inject(UserService);
  private toastr = inject(ToastrService);

  searchTerm: string = '';

  users: UserDTO[] = [];

  showNewUserModal = false;
  newUser: RegisterRequest = { name: '', lastName: '', pin: '', role: 'Waiter' };

  availableRoles = [
    { value: 'Admin', label: 'Gerente (Admin)' },
    { value: 'Waiter', label: 'Mesero' },
    { value: 'Chef', label: 'Cocina (Chef)' },
    { value: 'Cashier', label: 'Cajero' },
    { value: 'Barman', label: 'Bar (Barman)' },
  ];

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers() {
    this.userService.getUsers().subscribe({
      next: (data) => (this.users = data),
      error: (err) => this.toastr.error('Error al cargar usuarios', 'Error'),
    });
  }

  openModal() {
    this.newUser = { name: '', lastName: '', pin: '', role: 'Waiter' };
    this.showNewUserModal = true;
  }

  closeModal() {
    this.showNewUserModal = false;
  }

  createUser() {
    if (this.newUser.pin.length < 4) {
      this.toastr.warning('El PIN debe tener al menos 4 dígitos', 'Atención');
      return;
    }

    this.userService.registerUser(this.newUser).subscribe({
      next: () => {
        this.toastr.success('Empleado registrado correctamente', 'Éxito');
        this.closeModal();
        this.loadUsers();
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Error al registrar', 'Error');
      },
    });
  }

  changeRole(userId: number, newRole: string) {
    this.userService.updateRole(userId, newRole).subscribe({
      next: () => this.toastr.success('Rol actualizado correctamente', 'Éxito'),
      error: (err) =>
        this.toastr.error('No se pudo actualizar el rol', 'Error'),
    });
  }

  deleteUser(userId: number, userName: string) {
    if (confirm(`¿Estás seguro de que deseas dar de baja a ${userName}?`)) {
      this.userService.deleteUser(userId).subscribe({
        next: () => {
          this.toastr.success('Usuario eliminado', 'Éxito');
          this.loadUsers();
        },
        error: (err) =>
          this.toastr.error(err.error?.message || 'Error al eliminar', 'Error'),
      });
    }
  }

  get filteredUsers() {
    if (!this.searchTerm) return this.users;
    return this.users.filter(u =>
      u.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      u.id.toString().includes(this.searchTerm)
    );
  }
}
