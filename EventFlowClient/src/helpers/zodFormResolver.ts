import { zodResolver } from "@hookform/resolvers/zod";
import type { FieldValues, Resolver } from "react-hook-form";
import type { z } from "zod";

export const zodFormResolver = <TSchema extends z.ZodType<FieldValues>>(schema: TSchema) =>
  zodResolver(schema as never) as unknown as Resolver<z.output<TSchema>, unknown, z.output<TSchema>>;
