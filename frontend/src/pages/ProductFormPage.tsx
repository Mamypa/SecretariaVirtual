import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { productService } from '../services/productService';
import type { CreateProductDto } from '../types/product';

const emptyForm: CreateProductDto = {
  name: '',
  description: '',
  price: 0,
  stock: 0,
};

export function ProductFormPage() {
  const navigate = useNavigate();
  const { id } = useParams();
  const [form, setForm] = useState<CreateProductDto>(emptyForm);
  const isEdit = Boolean(id);

  useEffect(() => {
    if (!id) return;
    productService.get(id).then((data) => {
      setForm({
        name: data.name,
        description: data.description ?? '',
        price: data.price,
        stock: data.stock,
      });
    });
  }, [id]);

  const handleChange = (field: keyof CreateProductDto, value: string) => {
    setForm((prev) => ({
      ...prev,
      [field]: field === 'price' || field === 'stock' ? Number(value) : value,
    }));
  };

  const handleSubmit = async (event: React.FormEvent) => {
    event.preventDefault();
    if (isEdit && id) {
      await productService.update(id, form);
    } else {
      await productService.create(form);
    }
    navigate('/products');
  };

  return (
    <div className="card">
      <h1>{isEdit ? 'Editar Produto' : 'Novo Produto'}</h1>
      <form className="form" onSubmit={handleSubmit}>
        <label>
          Nome
          <input value={form.name} onChange={(e) => handleChange('name', e.target.value)} />
        </label>
        <label>
          Descrição
          <textarea value={form.description} onChange={(e) => handleChange('description', e.target.value)} />
        </label>
        <label>
          Preço
          <input type="number" step="0.01" value={form.price} onChange={(e) => handleChange('price', e.target.value)} />
        </label>
        <label>
          Estoque
          <input type="number" value={form.stock} onChange={(e) => handleChange('stock', e.target.value)} />
        </label>
        <div className="form-actions">
          <button className="btn" type="submit">
            Salvar
          </button>
          <button className="btn btn-secondary" type="button" onClick={() => navigate('/products')}>
            Cancelar
          </button>
        </div>
      </form>
    </div>
  );
}
