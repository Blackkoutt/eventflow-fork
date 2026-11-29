import { z } from "zod";
import { MaxFileSizeAndTypeValidatorNotRequired } from "../validators/MaxFileSizeValidatorNotRequired";

export const NewsUpdateSchema = z.object({
  title: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki.")
    .max(60, "Nazwa powinna zawierać maksymalnie 60 znaków."),

  shortDescription: z
    .string({ error: (issue) => (issue.input === undefined ? "Krótki opis jest wymagany" : "Niepoprawny typ wartości") })
    .min(2, "Krótki opis powinien zawierać zawierać przynajmniej 2 znaki.")
    .max(300, "Krótki opis powinien zawierać maksymalnie 300 znaków."),

  longDescription: z
    .string({ error: (issue) => (issue.input === undefined ? "Długi opis jest wymagany" : "Niepoprawny typ wartości") })
    .min(2, "Długi opis powinien zawierać zawierać przynajmniej 2 znaki.")
    .max(2000, "Długi opis powinien zawierać maksymalnie 300 znaków."),

  newsPhoto: MaxFileSizeAndTypeValidatorNotRequired(10, ["image/jpeg"]).nullish(),
});

export type NewsUpdateRequest = z.infer<typeof NewsUpdateSchema>;
