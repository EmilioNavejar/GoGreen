import { Routes } from '@angular/router';
import { PosComponent } from './components/pos/pos.component';
import { KitchenComponent } from './components/kitchen/kitchen.component';
import { TablesComponent } from './components/tables/tables.component';
import { ReportsComponent } from './components/reports/reports.component';
import { ProductsComponent } from './components/products/products/products.component';
import { authGuard } from './security/auth.guard';
import { LoginComponent } from './components/login/login.component';
import { UsersComponent } from './components/users/users.component';
import { CashRegisterComponent } from './components/cash-register/cash-register.component';
import { InventoryComponent } from './components/inventory/inventory.component';
import { BarComponent } from './components/bar/bar.component';

export const routes: Routes = [
  { path: 'tables', component: TablesComponent, canActivate: [authGuard], data: { roles: ['Admin', 'Waiter'] } },
  { path: 'pos/:tableId', component: PosComponent, canActivate: [authGuard], data: { roles: ['Admin', 'Waiter'] } },

  { path: 'kitchen', component: KitchenComponent, canActivate: [authGuard], data: { roles: ['Admin', 'Chef'] } },
  { path: 'bar', component: BarComponent, canActivate: [authGuard], data: { roles: ['Admin', 'Barman'] } },

  { path: 'reports', component: ReportsComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'products', component: ProductsComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'users', component: UsersComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },
  { path: 'inventory', component: InventoryComponent, canActivate: [authGuard], data: { roles: ['Admin'] } },

  { path: 'cash', component: CashRegisterComponent, canActivate: [authGuard], data: { roles: ['Admin', 'Cashier'] } },

  { path: 'login', component: LoginComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' }
];
