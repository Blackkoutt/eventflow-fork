import { z } from "zod";

export const EventPassTypeUpdateSchema = z.object({
  price: z.preprocess(
    (value) => {
      if (value === "" || value === null || value === undefined) {
        return NaN;
      }
      return Number(value);
    },
    z
      .number({ error: "Cena jest wymagana" })
      .refine((val) => val >= 1 && val < 10000, "Cena musi być z zakresu (1-9999) zł.")
  ),

  renewalDiscountPercentage: z.preprocess(
    (value) => {
      if (value === "" || value === null || value === undefined) {
        return NaN;
      }
      return Number(value);
    },
    z
      .number({ error: "Procent zniżki jest wymagany" })
      .refine((val) => val >= 0 && val <= 100, "Procent zniżki wynosi od 0 do 100 %")
  ),
});

export type EventPassTypeUpdateRequest = z.infer<typeof EventPassTypeUpdateSchema>;
