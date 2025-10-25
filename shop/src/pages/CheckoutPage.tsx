import { useEffect, useMemo, useState } from "react";
import { loadStripe } from "@stripe/stripe-js";
import { Elements, PaymentElement, useElements, useStripe } from "@stripe/react-stripe-js";
import { useMutation } from "@tanstack/react-query";
import { createCheckout } from "../services/orderService";

const stripePromise = loadStripe(import.meta.env.VITE_STRIPE_PUBLISHABLE_KEY || "");

function CheckoutForm() {
  const stripe = useStripe();
  const elements = useElements();
  const [message, setMessage] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!stripe || !elements) return;

    setSubmitting(true);
    const { error } = await stripe.confirmPayment({
      elements,
      confirmParams: {
        return_url: window.location.origin + "/customer", // posle plaćanja
      },
    });

    if (error) setMessage(error.message || "Došlo je do greške.");
    setSubmitting(false);
  }

  return (
    <form className="stack-16" onSubmit={onSubmit}>
      <PaymentElement />
      <button className="btn primary" disabled={!stripe || submitting}>
        {submitting ? "Obrada…" : "Plati"}
      </button>
      {message && <div className="error">{message}</div>}
    </form>
  );
}

export default function CheckoutPage() {
  // 1) Tražimo clientSecret od backend-a
  const { mutate, data, isPending, error } = useMutation({
    mutationFn: () => createCheckout("eur"),
  });

  useEffect(() => {
    mutate(); // odmah zovi kad uđemo na stranicu
  }, [mutate]);

  const options = useMemo(() => {
    if (!data?.clientSecret) return undefined;
    return { clientSecret: data.clientSecret } as const;
  }, [data]);

  if (isPending) return <div className="card"><div className="card-body">Pripremam naplatu…</div></div>;
  if (error) return <div className="card error"><div className="card-body">Greška: {(error as any)?.message || "Neuspješna priprema plaćanja."}</div></div>;
  if (!options) return null;

  return (
    <div className="card">
      <div className="card-header">
        <h2 className="fw-600">Plaćanje</h2>
      </div>
      <div className="card-body">
        <Elements stripe={stripePromise} options={options}>
          <CheckoutForm />
        </Elements>
      </div>
    </div>
  );
}
