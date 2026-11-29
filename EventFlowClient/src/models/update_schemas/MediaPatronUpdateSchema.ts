import { z } from "zod";
import { MaxFileSizeAndTypeValidatorNotRequired } from "../validators/MaxFileSizeValidatorNotRequired";

export const MediaPatronUpdateSchema = z.object({
  name: z
    .string({ error: (issue) => (issue.input === undefined ? "Nazwa jest wymagana" : "Niepoprawny typ wartości") })
    .min(2, "Nazwa powinna zawierać przynajmniej 2 znaki.")
    .max(50, "Nazwa powinna zawierać maksymalnie 50 znaków."),

  mediaPatronPhoto: MaxFileSizeAndTypeValidatorNotRequired(10, ["image/jpeg"]).nullish(),
});

export type MediaPatronUpdateRequest = z.infer<typeof MediaPatronUpdateSchema>;
