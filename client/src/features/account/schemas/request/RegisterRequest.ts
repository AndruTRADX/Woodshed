import { optionalString, requiredString } from "@/shared/lib/utils";
import { z } from "zod";

export const RegisterRequestSchema = z.object({
  email: z.email().min(3).max(256),
  password: requiredString("Password", 6, 512)
    .regex(/[0-9]/, "Password must contain at least one digit")
    .regex(/[a-z]/, "Password must contain at least one lowercase letter")
    .regex(/[A-Z]/, "Password must contain at least one uppercase letter")
    .regex(/[^a-zA-Z0-9]/, "Password must contain at least one symbol"),
  nickName: requiredString("NickName", 3, 64),
  name: optionalString("Name", 155),
  lastName: optionalString("LastName", 155),
  biography: optionalString("Biography", 1024),
});

export type RegisterRequest = z.infer<typeof RegisterRequestSchema>;
