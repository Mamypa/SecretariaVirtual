import api from './api';
import type { Product, CreateProductDto, UpdateProductDto } from '../types/product';

export const productService = {
  async list() {
    const { data } = await api.get<Product[]>('/products');
    return data;
  },
  async get(id: string) {
    const { data } = await api.get<Product>(`/products/${id}`);
    return data;
  },
  async create(payload: CreateProductDto) {
    const { data } = await api.post<Product>('/products', payload);
    return data;
  },
  async update(id: string, payload: UpdateProductDto) {
    await api.put(`/products/${id}`, payload);
  },
  async remove(id: string) {
    await api.delete(`/products/${id}`);
  },
};
