import { useCallback } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Button } from "@sharedUi/button";
import { Spinner } from "@sharedUi/spinner";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@sharedUi/dialog";
import TextInput from "@sharedForms/TextInput";
import { Send } from "lucide-react";
import {
  CreatePostCommentRequestSchema,
  type CreatePostCommentRequest,
} from "@/features/posts/schemas/request/CreatePostCommentRequest";
import type { PostCommentResponse } from "@/features/posts/schemas/response/PostCommentResponse";

interface Props {
  comment: PostCommentResponse | null;
  isPending: boolean;
  onSave: (commentId: string, content: string) => Promise<unknown>;
  onClose: () => void;
}

export default function EditCommentDialog({
  comment,
  isPending,
  onSave,
  onClose,
}: Props) {
  const form = useForm<CreatePostCommentRequest>({
    resolver: zodResolver(CreatePostCommentRequestSchema),
    mode: "onTouched",
    values: { content: comment?.content ?? "" },
  });

  const {
    formState: { isValid, isDirty },
  } = form;

  const handleSubmit = useCallback(
    async ({ content }: CreatePostCommentRequest) => {
      if (!comment) return;
      await onSave(comment.id, content);
      onClose();
    },
    [comment, onSave, onClose],
  );

  const handleKeyDown = useCallback(
    (e: React.KeyboardEvent<HTMLTextAreaElement>) => {
      if (e.key === "Enter" && !e.shiftKey) {
        e.preventDefault();
        void form.handleSubmit(handleSubmit)();
      }
    },
    [form, handleSubmit],
  );

  return (
    <Dialog open={!!comment} onOpenChange={(open) => !open && onClose()}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Edit comment</DialogTitle>
          <DialogDescription>Update what you said.</DialogDescription>
        </DialogHeader>

        <form
          onSubmit={form.handleSubmit(handleSubmit)}
          className="flex gap-3 items-center"
        >
          <TextInput
            control={form.control}
            name="content"
            multiline
            rows={4}
            onKeyDown={handleKeyDown}
            disabled={isPending}
          />
          <Button
            type="submit"
            size="icon-xl"
            className="rounded-full aspect-square"
            disabled={isPending || !isValid || !isDirty}
            aria-label="Save comment"
          >
            {isPending ? <Spinner /> : <Send />}
          </Button>
        </form>
      </DialogContent>
    </Dialog>
  );
}
