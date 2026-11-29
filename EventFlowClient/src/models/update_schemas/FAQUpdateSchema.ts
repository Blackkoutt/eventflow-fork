import { z } from "zod";

export const FAQUpdateSchema = z.object({
  question: z
    .string({ error: (issue) => (issue.input === undefined ? "Pytanie jest wymagane" : "Niepoprawny typ wartości") })
    .min(2, "Pytanie powinno zawierać przynajmniej 2 znaki")
    .max(100, "Pytanie powinno zawierać maksymalnie 100 znaków"),

  answer: z
    .string({ error: (issue) => (issue.input === undefined ? "Odpowiedź jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Odpowiedź powinna zawierać przynajmniej 2 znaki")
    .max(1000, "Odpowiedź powinna zawierać maksymalnie 1000 znaków"),
});

export type FAQUpdateRequest = z.infer<typeof FAQUpdateSchema>;
