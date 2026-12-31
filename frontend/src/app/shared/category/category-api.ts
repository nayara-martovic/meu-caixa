import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';

export interface Category {
  id: string;
  name: string;
  notes: string | null;
}

@Injectable({ providedIn: 'root' })
export class CategoryApi {
  list() {
    return httpResource<Category[]>(() => '/api/categories', { defaultValue: [] });
  }
}
