import { z } from "zod";
import { MaxFileSizeAndTypeValidatorNotRequired } from "../validators/MaxFileSizeValidatorNotRequired";

export const HallTypeUpdateSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki.")
    .max(30, "Nazwa powinna zawierać maksymalnie 30 znaków."),

  description: z
    .string()
    .optional()
    .nullable()
    .transform((val) => (val === "" ? null : val))
    .refine((val) => {
      if (val !== undefined && val !== null) {
        return val.length >= 2 && val.length < 600;
      }
      return true;
    }, "Opis zawierać od 2 do 600 znaków."),

  equipmentIds: z.array(
    z.number({ error: (issue) => (issue.input === undefined ? "Wyposażenie jest wymagane" : "Niepoprawny typ wartości") })
  ),

  hallTypePhoto: MaxFileSizeAndTypeValidatorNotRequired(10, ["image/jpeg"]).nullish(),
});

export type HallTypeUpdateRequest = z.infer<typeof HallTypeUpdateSchema>;
