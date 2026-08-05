import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateProductDTO, Product, ProductDTO, UpdateProductDTO } from '../models/api-models';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private apiUrl = `${environment.apiUrl}/product`;
  private http = inject(HttpClient);

  constructor() { }

  getProducts(includeInactive:boolean = false):Observable<ProductDTO[]>
  {
    return this.http.get<ProductDTO[]>(`${this.apiUrl}?includeInactive=${includeInactive}`);
  }

  createProduct(product:CreateProductDTO):Observable<CreateProductDTO>
  {
    return this.http.post<CreateProductDTO>(this.apiUrl, product);
  }

  updateProduct(id:number,product:UpdateProductDTO){
    return this.http.put<Product>(`${this.apiUrl}/${id}`, product);
  }

  deleteProduct(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getRecipe(productId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${productId}/recipe`);
  }

  updateRecipe(productId: number, recipe: any[]): Observable<any> {
    return this.http.post(`${this.apiUrl}/${productId}/recipe`, recipe);
  }

}
