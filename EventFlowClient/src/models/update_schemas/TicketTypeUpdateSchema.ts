import { z } from "zod";

export const TicketTypeUpdateSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki.")
    .max(40, "Nazwa powinna zawierać maksymalnie 40 znaków."),
});

export type TicketTypeUpdateRequest = z.infer<typeof TicketTypeUpdateSchema>;
