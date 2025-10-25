// src/pages/CustomerPage.tsx
import { useMemo, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import api, { makeAbsolute } from "../lib/api"; // ⬅️ važno: makeAbsolute

type Product = {
  id: number;
  naziv: string;
  opis?: string;
  cena: number;
  kolicinaNaStanju: number;
  slikaUrl?: string | null; // može biti relativna putanja ili puni URL
};

type CartItem = {
  product: Product;
  qty: number;
};

const PRODUCTS_ROUTE = "/api/Products";

export default function CustomerPage() {
  const [search, setSearch] = useState("");
  const [cartOpen, setCartOpen] = useState(false);
  const [cart, setCart] = useState<CartItem[]>([]);

  const { data, isLoading, error } = useQuery({
    queryKey: ["products-public"],
    queryFn: async () => (await api.get<Product[]>(PRODUCTS_ROUTE)).data,
  });

  const filtered = useMemo(() => {
    const list = data ?? [];
    const s = search.trim().toLowerCase();
    if (!s) return list;
    return list.filter(
      (p) =>
        p.naziv.toLowerCase().includes(s) ||
        (p.opis ?? "").toLowerCase().includes(s)
    );
  }, [data, search]);

  function clampQty(qty: number, max: number) {
    if (!Number.isFinite(qty) || qty <= 0) return 1;
    if (!Number.isFinite(max) || max <= 0) return 1;
    return Math.min(Math.max(1, Math.floor(qty)), max);
  }

  function addToCart(p: Product, qty: number) {
    const max = Math.max(0, p.kolicinaNaStanju || 0);
    const addQty = clampQty(qty, max);
    setCart((prev) => {
      const ix = prev.findIndex((i) => i.product.id === p.id);
      if (ix >= 0) {
        const copy = [...prev];
        const newQty = clampQty(copy[ix].qty + addQty, max);
        copy[ix] = { product: p, qty: newQty };
        return copy;
      }
      return [...prev, { product: p, qty: addQty }];
    });
  }

  function setQty(pId: number, qty: number) {
    setCart((prev) =>
      prev
        .map((i) =>
          i.product.id === pId
            ? {
                ...i,
                qty: clampQty(qty, Math.max(0, i.product.kolicinaNaStanju || 0)),
              }
            : i
        )
        .filter((i) => i.qty > 0)
    );
  }

  function removeItem(pId: number) {
    setCart((prev) => prev.filter((i) => i.product.id !== pId));
  }

  const total = cart.reduce(
    (sum, i) => sum + (Number(i.product.cena) || 0) * i.qty,
    0
  );
  const itemsCount = cart.reduce((n, i) => n + i.qty, 0);

  return (
    <div className="stack-16">
      {/* Top tools */}
      <div className="card">
        <div className="card-header row space-between center-v">
          <div className="row gap-8">
            <input
              className="input"
              placeholder="Pretraga proizvoda…"
              aria-label="Pretraga proizvoda"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>
          <button className="btn primary" onClick={() => setCartOpen(true)}>
            Korpa ({itemsCount})
          </button>
        </div>
      </div>

      {/* Listing (3 u redu – koristi klasu iz CSS-a .catalog.grid-3) */}
      <div className="catalog grid-3 gap-16">
        {isLoading && <div className="card">Učitavanje…</div>}
        {error && (
          <div className="card error">
            Greška pri učitavanju: {(error as any)?.message || "Nepoznata"}
          </div>
        )}

        {!isLoading && filtered.length === 0 && (
          <div className="card muted">Nema proizvoda za dati upit.</div>
        )}

        {filtered.map((p) => (
          <ProductCard key={p.id} p={p} onAdd={addToCart} />
        ))}
      </div>

      {/* Drawer: Korpa */}
      {cartOpen && (
        <div className="drawer" role="dialog" aria-modal="true">
          <div className="drawer-panel">
            <div className="drawer-head row space-between center-v">
              <div className="fw-600">Moja korpa</div>
              <button className="btn" onClick={() => setCartOpen(false)}>
                ✕
              </button>
            </div>

            <div className="drawer-body">
              {cart.length === 0 ? (
                <div className="muted">Korpa je prazna.</div>
              ) : (
                <div className="stack-16">
                  {cart.map((i) => (
                    <div key={i.product.id} className="cart-line">
                      <div className="row gap-8">
                        {i.product.slikaUrl ? (
                          <img
                            src={makeAbsolute(i.product.slikaUrl)} 
                            alt={i.product.naziv}
                            className="thumb"
                          />
                        ) : (
                          <div className="thumb thumb-placeholder">—</div>
                        )}
                        <div>
                          <div className="fw-600">{i.product.naziv}</div>
                          <div className="muted">
                            {(Number(i.product.cena) || 0).toFixed(2)} €
                          </div>
                        </div>
                      </div>

                      <div className="row gap-8 right">
                        <input
                          className="input qty-input"
                          type="number"
                          min={1}
                          max={i.product.kolicinaNaStanju}
                          value={i.qty}
                          onChange={(e) =>
                            setQty(i.product.id, Number(e.target.value || 1))
                          }
                          aria-label="Količina"
                        />
                        <button
                          className="btn danger"
                          onClick={() => removeItem(i.product.id)}
                        >
                          Ukloni
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div className="drawer-foot row space-between center-v">
              <div className="fw-600">Ukupno: {total.toFixed(2)} €</div>
              <button
                className="btn primary"
                disabled={cart.length === 0}
                onClick={() =>
                  alert("Checkout (dummy). Sljedeći korak: npr. Stripe).")
                }
              >
                Poruči
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

/** Jedna kartica proizvoda */
function ProductCard({
  p,
  onAdd,
}: {
  p: Product;
  onAdd: (p: Product, qty: number) => void;
}) {
  const [qty, setQty] = useState(1);

  const max = Math.max(0, p.kolicinaNaStanju || 0);
  const canBuy = max > 0;

  return (
    <article className="card product-card">
      <a
        href={p.slikaUrl ? makeAbsolute(p.slikaUrl) : undefined}
        target="_blank"
        rel="noreferrer"
        className="product-media"
      >
        {p.slikaUrl ? (
          <img className="product-img" src={makeAbsolute(p.slikaUrl)} alt={p.naziv} />
        ) : (
          <div className="product-img placeholder">Bez slike</div>
        )}
      </a>

      <div className="product-body">
        <h3 className="product-title">{p.naziv}</h3>
        {p.opis && <p className="muted product-desc">{p.opis}</p>}
      </div>

      <div className="product-foot row gap-8 center-v space-between">
        <div className="price-wrap">
          <strong>{(Number(p.cena) || 0).toFixed(2)} €</strong>
          <span className={`badge ${canBuy ? "" : "badge-out"}`}>
            {canBuy ? `Na stanju: ${max}` : "Nema na stanju"}
          </span>
        </div>

        <div className="row gap-8">
          <input
            className="input qty-input"
            type="number"
            min={1}
            max={max}
            value={qty}
            onChange={(e) =>
              setQty(Math.max(1, Math.min(Number(e.target.value || 1), max)))
            }
            aria-label="Količina"
            disabled={!canBuy}
          />
          <button
            className="btn primary"
            disabled={!canBuy}
            onClick={() => onAdd(p, qty)}
            aria-label={`Dodaj ${p.naziv} u korpu`}
          >
            Dodaj u korpu
          </button>
        </div>
      </div>
    </article>
  );
}
