import { z } from "zod";
import DateFormatter from "../../helpers/DateFormatter";

export const HallRentUpdateSchema = z
  .object({
    hallId: z.preprocess(
      (value) => {
        if (value === "" || value === null || value === undefined) {
          return NaN;
        }
        return Number(value);
      },
      z
        .number({ error: "Sala jest wymagana" })
        .refine((val) => val >= 1 && val < Number.MAX_VALUE, "Id sali musi być większe od 0.")
    ),

    additionalServicesIds: z.array(
      z.number({ error: (issue) => (issue.input === undefined ? "Dodatkowe usługi są wymagane" : "Niepoprawny typ wartości") })
    ),

    startDate: z
      .preprocess((input) => DateFormatter.ParseDate(input as string), z.date())
      .refine(
        (date) => {
          return date >= new Date();
        },
        { message: `Data początkowa nie może być wcześniejsza niż obcena data` }
      ),
    endDate: z
      .preprocess((input) => DateFormatter.ParseDate(input as string), z.date())
      .refine(
        (date) => {
          return date >= new Date();
        },
        { message: `Data końcowa nie może być wcześniejsza niż obcena data` }
      ),
  })
  .refine(
    (data) =>
      new Date(data.endDate).getTime() - new Date(data.startDate).getTime() >= 5 * 60 * 1000,
    {
      message: "Data zakończenia musi być co najmniej 5 minut po dacie początkowej",
    }
  )
  .refine(
    (data) =>
      new Date(data.endDate).getTime() - new Date(data.startDate).getTime() <= 24 * 60 * 60 * 1000,
    {
      message: `Czas trwania rezerwacji sali nie może przekraczać ${24} godzin`,
    }
  );

export type HallRentUpdateRequest = z.infer<typeof HallRentUpdateSchema>;
