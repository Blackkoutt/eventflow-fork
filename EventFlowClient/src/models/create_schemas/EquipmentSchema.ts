import { z } from "zod";

export const EquipmentSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki")
    .max(40, "Nazwa powinna zawierać maksymalnie 40 znaków"),
  description: z
    .string({ error: "Niepoprawny typ wartości" })
    .transform((val) => (val === "" ? null : val))
    .refine((val) => {
      if (val !== undefined && val !== null) {
        return val.length >= 2 && val.length < 200;
      }
      return true;
    }, "Opis zawierać od 2 do 200 znaków."),
});

export type EquipmentRequest = z.infer<typeof EquipmentSchema>;
