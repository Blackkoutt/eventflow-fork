import { z } from "zod";
import { EventFestivalTicketSchema } from "./EventFestivalTicketSchema";
import { MaxFileSizeAndTypeValidatorNotRequired } from "../validators/MaxFileSizeValidatorNotRequired";

export const FestivalSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki")
    .max(60, "Nazwa powinna zawierać maksymalnie 60 znaków"),

  shortDescription: z
    .string({ error: (issue) => (issue.input === undefined ? "Krótki opis jest wymagany" : "Niepoprawny typ wartości") })
    .min(2, "Krótki opis powinien zawierać przynajmniej 2 znaki")
    .max(300, "Krótki opis powinien zawierać maksymalnie 300 znaków"),
  eventIds: z
    .array(
      z.number({ error: (issue) => (issue.input === undefined ? "Wydarzenia są wymagane" : "Niepoprawny typ wartości") })
    )
    .refine((arr) => arr.length > 0, "Lista wydarzeń nie może być pusta"),
  mediaPatronIds: z.array(
    z.number({ error: (issue) => (issue.input === undefined ? "Patroni medialni są wymagani" : "Niepoprawny typ wartości") })
  ),
  organizerIds: z.array(
    z.number({ error: (issue) => (issue.input === undefined ? "Organizatorzy są wymagani" : "Niepoprawny typ wartości") })
  ),
  sponsorIds: z.array(
    z.number({ error: (issue) => (issue.input === undefined ? "Sponsorzy są wymagani" : "Niepoprawny typ wartości") })
  ),
  longDescription: z
    .string()
    .optional()
    .nullable()
    .transform((val) => (val === "" ? null : val))
    .refine((val) => {
      if (val !== undefined && val !== null) {
        return val.length >= 2 && val.length <= 2000;
      }
      return true;
    }, "Długi opis powinien zawierać od 2 do 2000 znaków."),
  festivalPhoto: MaxFileSizeAndTypeValidatorNotRequired(10, ["image/jpeg"]).nullish(),
  festivalTickets: z.array(EventFestivalTicketSchema).optional(),
});

export type FestivalRequest = z.infer<typeof FestivalSchema>;
