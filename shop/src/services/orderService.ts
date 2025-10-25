import api from "../lib/api";

export type CheckoutResponseDto = {
  orderId: number;
  clientSecret: string;
  amountInCents: number;
  currency: string; // "eur"
};

export async function createCheckout(currency = "eur") {
  const { data } = await api.post<CheckoutResponseDto>(
    `/api/Orders/checkout?currency=${currency}`
  );
  return data;
}
