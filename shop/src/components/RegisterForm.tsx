import React, { useState } from 'react'
import { register, type RegisterDto } from '../services/authService'
import { useAuth } from '../context/AuthContext'
import { useNavigate } from 'react-router-dom'

export default function RegisterForm() {
  const { login: saveAuth } = useAuth()
  const navigate = useNavigate()
  const [form, setForm] = useState({
    email: '', korisnickoIme: '', lozinka: '', potvrdaLozinke: '', ime: '', prezime: '',
  })
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const onChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target
    setForm((f) => ({ ...f, [name]: value }))
  }

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setLoading(true)
    setError('')
    setSuccess('')
    try {
      const payload: RegisterDto = {
        Email: form.email,
        KorisnickoIme: form.korisnickoIme || undefined,
        Lozinka: form.lozinka,
        PotvrdaLozinke: form.potvrdaLozinke,
        Ime: form.ime || undefined,
        Prezime: form.prezime || undefined,
      }
      const res = await register(payload)
      if (res?.token) {
        saveAuth(res)
        setSuccess('Registracija uspješna!')
        const role =
          (res.user?.Uloga as string) ||
          (res.user?.uloga as string) ||
          (res.user?.role as string) ||
          'Customer'
        if (role === 'Admin') navigate('/admin', { replace: true })
        else navigate('/customer', { replace: true })
      }
    } catch (err: any) {
      setError(err?.response?.data?.message || 'Greška pri registraciji.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={onSubmit} className="form">
      <h2>Registracija</h2>

      <label htmlFor="reg-email">Email</label>
      <input id="reg-email" name="email" type="email" value={form.email} onChange={onChange} required placeholder="npr. korisnik@domen.com" />

      <label htmlFor="reg-user">Korisničko ime (opciono)</label>
      <input id="reg-user" name="korisnickoIme" value={form.korisnickoIme} onChange={onChange} placeholder="npr. milan123" />

      <label htmlFor="reg-pass">Lozinka</label>
      <input id="reg-pass" name="lozinka" type="password" value={form.lozinka} onChange={onChange} required placeholder="Min. 6 karaktera" />

      <label htmlFor="reg-pass2">Potvrda lozinke</label>
      <input id="reg-pass2" name="potvrdaLozinke" type="password" value={form.potvrdaLozinke} onChange={onChange} required placeholder="Ponovite lozinku" />

      <label htmlFor="reg-ime">Ime (opciono)</label>
      <input id="reg-ime" name="ime" value={form.ime} onChange={onChange} placeholder="npr. Marija" />

      <label htmlFor="reg-prezime">Prezime (opciono)</label>
      <input id="reg-prezime" name="prezime" value={form.prezime} onChange={onChange} placeholder="npr. Petrović" />

      {loading && <span role="status" aria-live="polite" className="srOnly">Obrada registracije…</span>}
      {error && <p className="msgError" role="status" aria-live="polite">{error}</p>}
      {success && <p className="msgOk" role="status" aria-live="polite">{success}</p>}

      <button disabled={loading}>{loading ? 'Slanje…' : 'Registruj se'}</button>
    </form>
  )
}
