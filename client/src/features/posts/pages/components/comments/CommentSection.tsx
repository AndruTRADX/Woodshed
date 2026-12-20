import { useCallback, useState } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { Separator } from "@sharedUi/separator";
import CommentList from "./CommentList";
import CommentForm from "./CommentForm";
import EditCommentDialog from "./EditCommentDialog";
import type { UserResponse } from "@/shared/schemas/response/UserResponse";
import type { PostCommentResponse } from "@/features/posts/schemas/response/PostCommentResponse";
import { useConfirmDialog } from "@/shared/hooks/useConfirmDialog";
import { useCommentsHub } from "@/features/posts/hooks/signalR/useCommentsHub";

interface Props {
  postId: string;
}

export default function CommentsSection({ postId }: Props) {
  const queryClient = useQueryClient();
  const currentUserId = queryClient.getQueryData<UserResponse>(["user"])?.id;
  const { confirmDelete } = useConfirmDialog();
  const [editingComment, setEditingComment] =
    useState<PostCommentResponse | null>(null);

  const {
    comments,
    isLoadingComments,
    hasMoreComments,
    loadMoreComments,
    sendCommentAsync,
    isPendingSendComment,
    updateCommentAsync,
    isPendingUpdateComment,
    deleteCommentAsync,
  } = useCommentsHub(postId);

  const handleSaveEdit = useCallback(
    (commentId: string, content: string) =>
      updateCommentAsync({ commentId, content }),
    [updateCommentAsync],
  );

  const handleCloseEdit = useCallback(() => setEditingComment(null), []);

  const handleDelete = useCallback(
    (commentId: string) => {
      confirmDelete({
        title: "Delete comment",
        description: "Are you sure you want to delete this comment?",
        onConfirm: () => deleteCommentAsync(commentId),
      });
    },
    [confirmDelete, deleteCommentAsync],
  );

  return (
    <>
      <Separator />

      <CommentList
        comments={comments}
        currentUserId={currentUserId}
        isLoadingComments={isLoadingComments}
        hasMoreComments={hasMoreComments}
        onLoadMore={() => void loadMoreComments()}
        onEdit={setEditingComment}
        onDelete={handleDelete}
      />

      <Separator />

      <CommentForm
        onSubmit={sendCommentAsync}
        isPending={isPendingSendComment}
      />

      <EditCommentDialog
        comment={editingComment}
        isPending={isPendingUpdateComment}
        onSave={handleSaveEdit}
        onClose={handleCloseEdit}
      />
    </>
  );
}
