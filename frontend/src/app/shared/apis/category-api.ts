import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Category } from '@shared/models/category';

@Injectable({ providedIn: 'root' })
export class CategoryApi {
  public list() {
    return httpResource<Category[]>(() => '/api/categories', { defaultValue: [] });
  }
}
