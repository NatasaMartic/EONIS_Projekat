import React from 'react'
import RegisterForm from '../components/RegisterForm'

export default function RegisterPage() {
  return (
    <section className="centerWrap">
      <div className="authCard">
        <h1 className="authTitle">Registracija</h1>
        <p className="authSubtitle">Kreirajte nalog i otkrijte poklone ✨</p>
        <RegisterForm />
      </div>
    </section>
  )
}
