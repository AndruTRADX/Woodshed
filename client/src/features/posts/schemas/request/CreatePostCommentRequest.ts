import { requiredString } from "@/shared/lib/utils";
import { z } from "zod";

export const CreatePostCommentRequestSchema = z.object({
  content: requiredString("Content", 1, 1024),
});

export type CreatePostCommentRequest = z.infer<
  typeof CreatePostCommentRequestSchema
>;
