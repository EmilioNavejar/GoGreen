import { Component, inject, OnInit } from '@angular/core';
import {
  CreateProductDTO,
  Ingredient,
  ProductDTO,
  UpdateProductDTO,
  ModifierGroup,
} from '../../../models/api-models';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from '../../shared/header/header.component';
import { ProductService } from '../../../services/product.service';
import { ToastrService } from 'ngx-toastr';
import { FormsModule } from '@angular/forms';
import Swal from 'sweetalert2';
import { IngredientService } from '../../../services/ingredient.service';
import { ModifierService } from '../../../services/modifier.service';

@Component({
  selector: 'app-products',
  imports: [CommonModule, HeaderComponent, FormsModule],
  templateUrl: './products.component.html',
  styleUrl: './products.component.css',
})
export class ProductsComponent implements OnInit {
  private productService = inject(ProductService);
  private toastr = inject(ToastrService);
  private ingredientService = inject(IngredientService);
  private modifierService = inject(ModifierService);

  activeTab: 'products' | 'modifiers' = 'products';

  showModal: boolean = false;
  isDragging: boolean = false;
  isEditing: boolean = false;
  editingProductId: number | null = null;
  showRecipeModal = false;
  selectedProduct: any = null;
  currentRecipe: any[] = [];
  availableIngredients: Ingredient[] = [];
  selectedIngredientId: number | string = '';
  quantityNeeded: number = 0;
  activeCategoryId: number = 0;
  products: ProductDTO[] = [];
  filteredProducts: ProductDTO[] = [];
  categories = [
    { id: 0, name: 'Todo' },
    { id: 1, name: 'Entradas' },
    { id: 2, name: 'Platos Fuertes' },
    { id: 3, name: 'Bebidas' },
    { id: 4, name: 'Postres' },
  ];
  productForm: CreateProductDTO = {
    name: '',
    description: '',
    price: 0,
    category: 0,
    stock: 0,
    imageUrl: '',
    modifierGroupIds: [],
  };

  modifierGroups: ModifierGroup[] = [];
  showModifierModal: boolean = false;
  isEditingModifier: boolean = false;
  editingModifierId: number | null = null;
  modifierForm = {
    name: '',
    type: 'checkbox',
    options: [{ name: '', price: 0 }],
  };


  currentPage: number = 1;
  itemsPerPage: number = 8;

  ngOnInit() {
    this.loadProducts();
    this.loadModifiers();
  }

  loadProducts() {
    this.productService.getProducts(true).subscribe({
      next: (data) => {
        this.products = data;
        this.filterByCategory(this.activeCategoryId);
      },
      error: (err) => this.toastr.error('Error al cargar los productos'),
    });
  }

  filterByCategory(categoryId: number) {
    this.activeCategoryId = categoryId;
    this.currentPage = 1;
    if (categoryId === 0) {
      this.filteredProducts = [...this.products];
    } else {
      this.filteredProducts = this.products.filter(
        (p) => p.category === categoryId,
      );
    }
  }

  getCategoryName(id: number): string {
    return this.categories.find((c) => c.id === id)?.name || 'Sin Categoría';
  }

  openCreateModal() {
    this.isEditing = false;
    this.editingProductId = null;
    this.resetForm();
    this.showModal = true;
    document.body.style.overflow = 'hidden';
  }

  openEditModal(product: ProductDTO) {
    this.isEditing = true;
    this.editingProductId = product.id;
    this.productForm = {
      name: product.name,
      description: product.description,
      price: product.price,
      category: product.category,
      stock: product.stock,
      imageUrl: product.imageUrl || '',
      modifierGroupIds: product.modifierGroups ? product.modifierGroups.map(g => g.id) : []
    };
    this.showModal = true;
    document.body.style.overflow = 'hidden';
  }

  closeModal() {
    this.showModal = false;
    document.body.style.overflow = 'auto';
  }

  toggleModifierGroup(groupId: number) {
    if (!this.productForm.modifierGroupIds) {
      this.productForm.modifierGroupIds = [];
    }

    const index = this.productForm.modifierGroupIds.indexOf(groupId);
    if (index > -1) {
      this.productForm.modifierGroupIds.splice(index, 1);
    } else {
      this.productForm.modifierGroupIds.push(groupId);
    }
  }

  resetForm() {
    this.productForm = {
      name: '',
      description: '',
      price: null as unknown as number,
      category: 0,
      stock: 0,
      imageUrl: '',
      modifierGroupIds: [],
    };
  }
  saveProduct() {
    if (
      !this.productForm.name ||
      !this.productForm.price ||
      this.productForm.category === 0 ||
      this.productForm.stock === null
    ) {
      this.toastr.warning('Llena los campos obligatorios');
      return;
    }

    if (this.isEditing && this.editingProductId) {
      const currentProduct = this.products.find(
        (p) => p.id === this.editingProductId,
      );
      const updateData: UpdateProductDTO = {
        ...this.productForm,
        isActive: currentProduct ? currentProduct.isActive : true,
      };
      this.productService
        .updateProduct(this.editingProductId, updateData)
        .subscribe({
          next: () => {
            this.toastr.success('Producto actualizado');
            this.closeModal();
            this.loadProducts();
          },
        });
    } else {
      if (!this.productForm.imageUrl) this.productForm.imageUrl = '🍽️';
      this.productService.createProduct(this.productForm).subscribe({
        next: () => {
          this.toastr.success('Producto creado');
          this.closeModal();
          this.loadProducts();
        },
      });
    }
  }

  toggleActiveStatus(product: ProductDTO) {
    const updateData: UpdateProductDTO = {
      ...product,
      isActive: !product.isActive,
    };
    this.productService.updateProduct(product.id, updateData).subscribe({
      next: () => {
        this.toastr.success(
          `Producto ${product.isActive ? 'desactivado' : 'activado'}`,
        );
        this.loadProducts();
      },
    });
  }

  deleteProduct(id: number, name: string) {
    Swal.fire({
      title: `¿Estás seguro de que deseas eliminar "${name}"?`,
      text: '¡Esta acción no se puede deshacer!',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'No, cancelar',
    }).then((result) => {
      if (result.isConfirmed) {
        this.productService.deleteProduct(id).subscribe({
          next: () => {
            this.toastr.success('Producto eliminado');
            this.loadProducts();
          },
          error: () => this.toastr.error('Error al eliminar el producto'),
        });
      }
    });
  }

  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragging = true;
  }
  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
  }
  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragging = false;
  }

  openRecipeModal(product: any) {
    this.selectedProduct = product;
    this.currentRecipe = [];
    this.showRecipeModal = true;
    this.ingredientService
      .getAll()
      .subscribe((data) => (this.availableIngredients = data));
    this.productService
      .getRecipe(product.id)
      .subscribe((recipe) => (this.currentRecipe = recipe));
  }

  closeRecipeModal() {
    this.showRecipeModal = false;
    this.selectedProduct = null;
    this.selectedIngredientId = '';
    this.quantityNeeded = 0;
  }

  addIngredientToRecipe() {
    if (!this.selectedIngredientId || this.quantityNeeded <= 0) {
      this.toastr.warning('Selecciona un ingrediente y una cantidad válida');
      return;
    }
    const ingredient = this.availableIngredients.find(
      (i) => i.id == this.selectedIngredientId,
    );
    const exists = this.currentRecipe.find(
      (r) => r.ingredientId == this.selectedIngredientId,
    );
    if (exists) {
      this.toastr.warning('Este ingrediente ya está en la receta');
      return;
    }

    this.currentRecipe.push({
      ingredientId: ingredient?.id,
      ingredientName: ingredient?.name,
      unitOfMeasure: ingredient?.unitOfMeasure,
      quantityNeeded: this.quantityNeeded,
    });
    this.selectedIngredientId = '';
    this.quantityNeeded = 0;
  }

  removeIngredientFromRecipe(index: number) {
    this.currentRecipe.splice(index, 1);
  }

  saveRecipe() {
    this.productService
      .updateRecipe(this.selectedProduct.id, this.currentRecipe)
      .subscribe({
        next: () => {
          this.toastr.success('Receta guardada exitosamente');
          this.closeRecipeModal();
        },
        error: () => this.toastr.error('Error al guardar la receta'),
      });
  }

  loadModifiers() {
    this.modifierService.getModifiers().subscribe({
      next: (data) => (this.modifierGroups = data),
      error: () => this.toastr.error('Error al cargar modificadores'),
    });
  }

  openCreateModifierModal() {
    this.isEditingModifier = false;
    this.editingModifierId = null;
    this.modifierForm = {
      name: '',
      type: 'checkbox',
      options: [{ name: '', price: 0 }],
    };
    this.showModifierModal = true;
  }

  openEditModifierModal(group: ModifierGroup) {
    this.isEditingModifier = true;
    this.editingModifierId = group.id;
    this.modifierForm = {
      name: group.name,
      type: group.type,
      options: group.options.map((o) => ({ name: o.name, price: o.price })),
    };
    this.showModifierModal = true;
  }

  closeModifierModal() {
    this.showModifierModal = false;
  }

  addModifierOption() {
    this.modifierForm.options.push({ name: '', price: 0 });
  }

  removeModifierOption(index: number) {
    this.modifierForm.options.splice(index, 1);
  }

  saveModifierGroup() {
    if (!this.modifierForm.name || this.modifierForm.options.length === 0) {
      this.toastr.warning(
        'El grupo debe tener un nombre y al menos una opción.',
      );
      return;
    }

    if (this.isEditingModifier && this.editingModifierId) {
      this.modifierService
        .updateModifierGroup(this.editingModifierId, this.modifierForm)
        .subscribe({
          next: () => {
            this.toastr.success('Grupo de extras actualizado');
            this.closeModifierModal();
            this.loadModifiers();
          },
          error: () => this.toastr.error('Error al actualizar'),
        });
    } else {
      this.modifierService.createModifierGroup(this.modifierForm).subscribe({
        next: () => {
          this.toastr.success('Nuevo grupo de extras creado');
          this.closeModifierModal();
          this.loadModifiers();
        },
        error: () => this.toastr.error('Error al crear'),
      });
    }
  }

  deleteModifierGroup(id: number, name: string) {
    Swal.fire({
      title: `¿Eliminar "${name}"?`,
      text: 'Se quitará de todos los platillos',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar',
      confirmButtonColor: '#ef4444',
    }).then((result) => {
      if (result.isConfirmed) {
        this.modifierService.deleteModifierGroup(id).subscribe({
          next: () => {
            this.toastr.success('Modificador eliminado');
            this.loadModifiers();
          },
          error: () => this.toastr.error('Error al eliminar'),
        });
      }
    });
  }

  get paginatedProducts() {
    const startIndex = (this.currentPage - 1) * this.itemsPerPage;
    return this.filteredProducts.slice(startIndex, startIndex + this.itemsPerPage);
  }

  get totalPages() {
    return Math.ceil(this.filteredProducts.length / this.itemsPerPage);
  }

  nextPage() {
    if (this.currentPage < this.totalPages) this.currentPage++;
  }

  prevPage() {
    if (this.currentPage > 1) this.currentPage--;
  }

  handleImageError(event: any) {
    event.target.src = 'https://placehold.co/150x150/e2e8f0/64748b?text=Sin+Foto';
  }


}
