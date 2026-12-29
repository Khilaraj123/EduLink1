export interface Question {
  id: string;
  authorId: string;
  authorName?: string;
  title: string;
  body: string;
  tags: string[];
  upvoteCount: number;
  downvoteCount: number;
  answerCount: number;
  isAnswered: boolean;
  scopeType: string;
  scopeId?: string | null;
  createdAt: string;
}

export interface Answer {
  id: string;
  questionId: string;
  authorId: string;
  authorName?: string;
  body: string;
  upvoteCount: number;
  downvoteCount: number;
  isAccepted: boolean;
  createdAt: string;
}

export type VoteTargetType = 0 | 1; // 0 = Question, 1 = Answer

export interface VoteResult {
  targetId: string;
  upVoteCount: number;
  downVoteCount: number;
  userVote: number | null;
}

export interface Comment {
  id: string;
  authorId: string;
  targetType: VoteTargetType;
  targetId: string;
  body: string;
  createdAt: string;
  updatedAt?: string | null;
}

export interface CreateCommentInput {
  targetType: VoteTargetType;
  targetId: string;
  body: string;
}

export interface UpdateCommentInput {
  body: string;
}

export interface CreateQuestionInput {
  userId: string;
  title: string;
  content: string;
  scopeId?: string | null;
  scope?: string;
  tags?: string[];
  attachmentIds?: string[];
}

export interface UpdateQuestionInput {
  title: string;
  body: string;
  tags?: string; // Comma separated string from backend UpdateQuestionDto
}

export interface CreateAnswerInput {
  questionId: string;
  userId: string;
  content: string;
}

export interface UpdateAnswerInput {
  content: string;
}
