import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { IngredientService } from '../../services/ingredient.service';
import { HeaderComponent } from '../shared/header/header.component';
import { Ingredient } from '../../models/api-models';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './inventory.component.html'
})
export class InventoryComponent implements OnInit {
  private ingredientService = inject(IngredientService);
  private toastr = inject(ToastrService);

  ingredients: Ingredient[] = [];
  isLoading = true;

  ngOnInit() {
    this.loadIngredients();
  }

  loadIngredients() {
    this.isLoading = true;
    this.ingredientService.getAll().subscribe({
      next: (data) => {
        this.ingredients = data;
        this.isLoading = false;
      },
      error: () => {
        this.toastr.error('Error al cargar el inventario');
        this.isLoading = false;
      }
    });
  }

  receiveStock(ingredient: Ingredient) {
    Swal.fire({
      title: `Ingresar ${ingredient.name}`,
      text: `¿Cuántos ${ingredient.unitOfMeasure} acaban de llegar?`,
      input: 'number',
      inputAttributes: { min: '0', step: '0.1' },
      showCancelButton: true,
      confirmButtonText: 'Sumar al Inventario',
      cancelButtonText: 'Cancelar',
      confirmButtonColor: '#059669'
    }).then((result) => {
      if (result.isConfirmed && result.value) {
        const qty = parseFloat(result.value);
        if (qty > 0) {
          this.ingredientService.addStock(ingredient.id, qty).subscribe({
            next: () => {
              this.toastr.success(`Se sumaron ${qty} ${ingredient.unitOfMeasure} de ${ingredient.name}`);
              this.loadIngredients();
            },
            error: () => this.toastr.error('Error al actualizar stock')
          });
        }
      }
    });
  }

  createNewIngredient() {
    Swal.fire({
      title: 'Nuevo Ingrediente',
    html: `
        <div style="display: flex; flex-direction: column; gap: 1rem; text-align: left; padding: 0 1rem;">
          <div>
            <label class="text-sm font-bold text-slate-500 mb-1 block">Nombre del Insumo</label>
            <input id="swal-name" class="w-full bg-slate-50 border border-slate-300 rounded-lg px-4 py-3 outline-none focus:border-emerald-500" placeholder="Ej. Tomate, Harina">
          </div>
          
          <div>
            <label class="text-sm font-bold text-slate-500 mb-1 block">Unidad de Medida</label>
            <select id="swal-unit" class="w-full bg-slate-50 border border-slate-300 rounded-lg px-4 py-3 outline-none focus:border-emerald-500">
              <option value="" disabled selected>Selecciona una Unidad...</option>
              <option value="Kg">Kilogramos (Kg)</option>
              <option value="Gramos">Gramos (g)</option>
              <option value="Litros">Litros (L)</option>
              <option value="Mililitros">Mililitros (ml)</option>
              <option value="Piezas">Piezas (pz)</option>
              <option value="Cajas">Cajas</option>
              <option value="Latas">Latas</option>
            </select>
          </div>

          <div>
            <label class="text-sm font-bold text-slate-500 mb-1 block">Alerta de Stock Bajo (Mínimo)</label>
            <input id="swal-alert" type="number" class="w-full bg-slate-50 border border-slate-300 rounded-lg px-4 py-3 outline-none focus:border-emerald-500" placeholder="Ej. 5">
          </div>
        </div>
      `,
      focusConfirm: false,
      showCancelButton: true,
      confirmButtonText: 'Guardar',
      cancelButtonText: 'Cancelar',
      confirmButtonColor: '#059669',
      preConfirm: () => {
        const name = (document.getElementById('swal-name') as HTMLInputElement).value;
        const unit = (document.getElementById('swal-unit') as HTMLSelectElement).value; 
        const alert = parseFloat((document.getElementById('swal-alert') as HTMLInputElement).value);
        
        if (!name || !unit || isNaN(alert)) {
          Swal.showValidationMessage('Todos los campos son obligatorios. Asegúrate de seleccionar una unidad.');
          return false;
        }
        return { name, unitOfMeasure: unit, minimumStockAlert: alert, currentStock: 0 };
      }
    }).then((result) => {
      if (result.isConfirmed) {
        this.ingredientService.create(result.value).subscribe({
          next: () => {
            this.toastr.success('Ingrediente creado');
            this.loadIngredients();
          },
          error: () => this.toastr.error('Error al crear el ingrediente')
        });
      }
    });
  }

  deleteIngredient(id: number) {
    Swal.fire({
      title: '¿Eliminar ingrediente?',
      text: 'Ya no podrás usarlo en nuevas recetas.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ef4444'
    }).then((result) => {
      if (result.isConfirmed) {
        this.ingredientService.delete(id).subscribe({
          next: () => {
            this.toastr.success('Eliminado correctamente');
            this.loadIngredients();
          }
        });
      }
    });
  }
}