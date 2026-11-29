import { z } from "zod";

export const EventCategoryUpdateSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki")
    .max(30, "Nazwa powinna zawierać maksymalnie 30 znaków"),

  icon: z.string({ error: (issue) => (issue.input === undefined ? "Nazwa ikony z Font Awensome jest wymagana" : "Niepoprawny typ wartości") }),
  color: z
    .string({ error: (issue) => (issue.input === undefined ? "Kolor kategorii jest wymagany" : "Niepoprawny typ wartości") })
    .regex(/^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{8})$/, {
      message: "Kolor musi być w formacie HEX",
    }),
});

export type EventCategoryUpdateRequest = z.infer<typeof EventCategoryUpdateSchema>;
