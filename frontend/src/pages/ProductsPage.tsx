import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { productService } from '../services/productService';
import type { Product } from '../types/product';

export function ProductsPage() {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);

  const load = async () => {
    setLoading(true);
    const data = await productService.list();
    setProducts(data);
    setLoading(false);
  };

  useEffect(() => {
    load();
  }, []);

  const handleDelete = async (id: string) => {
    await productService.remove(id);
    await load();
  };

  if (loading) {
    return <div>Carregando...</div>;
  }

  return (
    <div>
      <div className="page-header">
        <h1>Produtos</h1>
        <Link className="btn" to="/products/new">
          Novo Produto
        </Link>
      </div>
      <div className="table">
        <div className="table-row table-head">
          <div>Nome</div>
          <div>Preço</div>
          <div>Estoque</div>
          <div>Ações</div>
        </div>
        {products.map((product) => (
          <div className="table-row" key={product.id}>
            <div>{product.name}</div>
            <div>R$ {product.price.toFixed(2)}</div>
            <div>{product.stock}</div>
            <div className="actions">
              <Link to={`/products/${product.id}/edit`}>Editar</Link>
              <button className="link" onClick={() => handleDelete(product.id)}>
                Excluir
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
