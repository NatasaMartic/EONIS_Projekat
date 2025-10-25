import { NavLink, Outlet, useNavigate } from "react-router-dom";
import { getRoleFromToken } from "../utils/auth";

export default function AdminLayout() {
  const navigate = useNavigate();
  const role = getRoleFromToken(localStorage.getItem("token"));

  if (role !== "Admin") {
    // zaštita ako je neko direktno pogodio /admin
    navigate("/login", { replace: true });
    return null;
  }

  return (
    <div className="stack-16">
      <div className="tabs row gap-8">
        <NavLink to="/admin/products" className="tab">Proizvodi</NavLink>
        <NavLink to="/admin/users" className="tab">Korisnici</NavLink>
        <NavLink to="/admin/orders" className="tab">Porudžbine</NavLink>
        <NavLink to="/admin/transactions" className="tab">Transakcije</NavLink>
        <NavLink to="/admin/profile" className="tab">Profil</NavLink>
       
      </div>

      <div className="card">
        <Outlet />
      </div>
    </div>
  );
}
