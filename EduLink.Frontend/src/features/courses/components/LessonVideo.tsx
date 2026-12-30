import React, { useMemo, useState } from 'react';
import { PlayCircle, FileText, CheckCircle, XCircle, HelpCircle, RotateCcw } from 'lucide-react';
import type { Lesson } from '../types/lesson.types';
import type { QuizQuestion } from '../editor/QuizBuilder';
import { parseVideoSource } from '../utils/videoEmbed';
import RichLessonContent from './RichLessonContent';

interface LessonVideoProps {
  lesson: Lesson;
  isCompleted: boolean;
  onComplete: () => Promise<unknown>;
}

const parseQuizQuestions = (rawContent?: string | null): QuizQuestion[] => {
  if (!rawContent) return [];
  try {
    const parsed: unknown = JSON.parse(rawContent);
    if (!Array.isArray(parsed)) return [];
    return parsed.filter(
      (q): q is QuizQuestion =>
        typeof q === 'object' &&
        q !== null &&
        typeof (q as QuizQuestion).questionText === 'string' &&
        Array.isArray((q as QuizQuestion).options) &&
        typeof (q as QuizQuestion).correctOptionIndex === 'number'
    );
  } catch {
    return [];
  }
};

export const LessonVideo: React.FC<LessonVideoProps> = ({
  lesson,
  isCompleted,
  onComplete,
}) => {
  const [selectedAnswers, setSelectedAnswers] = useState<Record<number, number>>({});
  const [quizSubmitted, setQuizSubmitted] = useState(false);

  const answerStorageKey = `quiz-text-answer-${lesson.id}`;
  const [openAnswer, setOpenAnswer] = useState<string>(() => {
    try {
      return localStorage.getItem(answerStorageKey) || '';
    } catch {
      return '';
    }
  });
  const [openAnswerSubmitted, setOpenAnswerSubmitted] = useState<boolean>(() => {
    try {
      return Boolean(localStorage.getItem(answerStorageKey));
    } catch {
      return false;
    }
  });

  const handleSubmitOpenAnswer = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!openAnswer.trim()) return;
    try {
      localStorage.setItem(answerStorageKey, openAnswer.trim());
    } catch {
      // Ignore storage quota issues
    }
    setOpenAnswerSubmitted(true);
    await onComplete();
  };

  const parsedVideo = useMemo(
    () => (lesson.type === 'Video' ? parseVideoSource(lesson.videoUrl) : null),
    [lesson.type, lesson.videoUrl]
  );

  const quizQuestions = useMemo(
    () => (lesson.type === 'Quiz' ? parseQuizQuestions(lesson.content) : []),
    [lesson.type, lesson.content]
  );

  const correctCount = useMemo(() => {
    return quizQuestions.reduce(
      (acc, q, idx) => acc + (selectedAnswers[idx] === q.correctOptionIndex ? 1 : 0),
      0
    );
  }, [quizQuestions, selectedAnswers]);

  const allQuestionsAnswered =
    quizQuestions.length > 0 &&
    quizQuestions.every((_, idx) => selectedAnswers[idx] !== undefined);

  const handleSubmitQuiz = async () => {
    setQuizSubmitted(true);
    await onComplete();
  };

  const handleRetakeQuiz = () => {
    setSelectedAnswers({});
    setQuizSubmitted(false);
  };

  const renderCompleteButton = () => (
    <button
      type="button"
      onClick={onComplete}
      disabled={isCompleted}
      className={`inline-flex items-center gap-2 px-4 py-2 text-sm font-bold rounded-lg transition-all border ${
        isCompleted
          ? 'bg-emerald-50 text-emerald-600 border-emerald-200 dark:bg-emerald-950/20 dark:text-emerald-400 dark:border-emerald-800/50'
          : 'bg-violet-600 text-white border-violet-600 hover:bg-violet-700'
      }`}
    >
      <CheckCircle size={16} />
      {isCompleted ? 'Completed' : 'Mark as Completed'}
    </button>
  );

  const renderPlayer = () => {
    switch (lesson.type) {
      case 'Video':
        return (
          <div className="space-y-3">
            <div className="bg-black aspect-video w-full rounded-xl overflow-hidden relative flex items-center justify-center border border-gray-200 dark:border-zinc-800">
              {!parsedVideo ? (
                <div className="text-center text-gray-500 p-6">
                  <PlayCircle size={48} className="mx-auto mb-2 text-zinc-700" />
                  <p className="text-sm font-semibold">Video source missing.</p>
                </div>
              ) : parsedVideo.provider === 'youtube' || parsedVideo.provider === 'facebook' ? (
                <iframe
                  src={parsedVideo.embedUrl}
                  title={lesson.title}
                  className="w-full h-full border-0"
                  allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
                  allowFullScreen
                />
              ) : (
                <video
                  src={parsedVideo.embedUrl}
                  controls
                  className="w-full h-full object-contain"
                  onEnded={onComplete}
                />
              )}
            </div>

            <div className="flex justify-end">
              {renderCompleteButton()}
            </div>
          </div>
        );

      case 'Article':
        return (
          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-6 shadow-sm space-y-5">
            <div className="flex items-center gap-2 border-b border-gray-100 dark:border-zinc-800 pb-3">
              <FileText className="text-violet-600" size={20} />
              <h3 className="font-bold text-gray-900 dark:text-white text-base">
                Reading Lesson
              </h3>
            </div>

            <RichLessonContent content={lesson.content || ''} />

            <div className="flex justify-end pt-3 border-t border-gray-100 dark:border-zinc-800">
              {renderCompleteButton()}
            </div>
          </div>
        );

      case 'Quiz':
        return (
          <div className="bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-800 rounded-xl p-6 shadow-sm space-y-5">
            <div className="flex items-center justify-between gap-3 border-b border-gray-100 dark:border-zinc-800 pb-3">
              <div className="flex items-center gap-2">
                <HelpCircle className="text-violet-600" size={20} />
                <h3 className="font-bold text-gray-900 dark:text-white text-base">
                  Lesson Quiz
                </h3>
              </div>
              {quizQuestions.length > 0 && (
                <span className="text-xs font-semibold text-gray-400">
                  {quizQuestions.length} {quizQuestions.length === 1 ? 'question' : 'questions'}
                </span>
              )}
            </div>

            {quizQuestions.length === 0 ? (
              lesson.content && lesson.content.trim() ? (
                <form onSubmit={handleSubmitOpenAnswer} className="space-y-4">
                  <div className="p-4 rounded-xl bg-gray-50 dark:bg-zinc-900/50 border border-gray-200 dark:border-zinc-800">
                    <span className="text-[11px] font-bold uppercase tracking-wider text-violet-600 dark:text-violet-400">
                      Question
                    </span>
                    <p className="text-base font-bold text-gray-900 dark:text-white mt-1 whitespace-pre-wrap">
                      {lesson.content}
                    </p>
                  </div>

                  {openAnswerSubmitted ? (
                    <div
                      role="status"
                      className="rounded-xl p-4 border border-emerald-200 dark:border-emerald-800/50 bg-emerald-50 dark:bg-emerald-950/30 space-y-2"
                    >
                      <div className="flex items-center justify-between gap-2">
                        <span className="inline-flex items-center gap-1.5 text-sm font-bold text-emerald-800 dark:text-emerald-300">
                          <CheckCircle size={16} />
                          Answer Submitted
                        </span>
                        <button
                          type="button"
                          onClick={() => setOpenAnswerSubmitted(false)}
                          className="inline-flex items-center gap-1 px-2.5 py-1 rounded-md bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-700 text-xs font-bold text-gray-700 dark:text-zinc-200 hover:bg-gray-50"
                        >
                          <RotateCcw size={12} />
                          Edit Answer
                        </button>
                      </div>
                      <p className="text-sm text-gray-700 dark:text-zinc-200 whitespace-pre-wrap">
                        {openAnswer}
                      </p>
                    </div>
                  ) : (
                    <>
                      <div className="space-y-1.5">
                        <label
                          htmlFor="open-quiz-answer"
                          className="block text-xs font-bold text-gray-600 dark:text-zinc-300"
                        >
                          Your Answer
                        </label>
                        <textarea
                          id="open-quiz-answer"
                          required
                          rows={4}
                          value={openAnswer}
                          onChange={(e) => setOpenAnswer(e.target.value)}
                          placeholder="Write your answer here..."
                          className="w-full text-sm px-3.5 py-2.5 rounded-lg border border-gray-300 dark:border-zinc-700 bg-white dark:bg-zinc-800 text-gray-900 dark:text-white focus:outline-none focus:ring-2 focus:ring-violet-500/30 focus:border-violet-500"
                        />
                      </div>

                      <div className="flex justify-end">
                        <button
                          type="submit"
                          disabled={!openAnswer.trim()}
                          className="px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:bg-violet-400 disabled:cursor-not-allowed text-white font-bold rounded-lg text-sm transition-all"
                        >
                          Submit Answer
                        </button>
                      </div>
                    </>
                  )}
                </form>
              ) : (
                <div className="text-center py-8 space-y-3">
                  <p className="text-sm text-gray-500 dark:text-zinc-400">
                    This quiz doesn&apos;t have any questions configured yet.
                  </p>
                  {renderCompleteButton()}
                </div>
              )
            ) : (
              <div className="space-y-6">
                {quizSubmitted && (
                  <div
                    role="status"
                    className={`rounded-xl p-4 border flex flex-wrap items-center justify-between gap-3 ${
                      correctCount === quizQuestions.length
                        ? 'bg-emerald-50 dark:bg-emerald-950/30 border-emerald-200 dark:border-emerald-800/50 text-emerald-900 dark:text-emerald-300'
                        : 'bg-amber-50 dark:bg-amber-950/25 border-amber-200 dark:border-amber-800/50 text-amber-900 dark:text-amber-200'
                    }`}
                  >
                    <div>
                      <p className="font-bold text-sm">
                        Score: {correctCount} / {quizQuestions.length} (
                        {Math.round((correctCount / quizQuestions.length) * 100)}%)
                      </p>
                      <p className="text-xs opacity-80 mt-0.5">
                        Review the feedback below for each question.
                      </p>
                    </div>
                    <button
                      type="button"
                      onClick={handleRetakeQuiz}
                      className="inline-flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-white dark:bg-zinc-900 border border-gray-200 dark:border-zinc-700 text-xs font-bold text-gray-700 dark:text-zinc-200 hover:bg-gray-50"
                    >
                      <RotateCcw size={13} />
                      Retake Quiz
                    </button>
                  </div>
                )}

                {quizQuestions.map((question, qIdx) => {
                  const chosen = selectedAnswers[qIdx];
                  const isCorrect = chosen === question.correctOptionIndex;

                  return (
                    <div key={qIdx} className="space-y-2.5">
                      <p className="text-sm font-bold text-gray-900 dark:text-white">
                        {qIdx + 1}. {question.questionText}
                      </p>

                      <div className="space-y-2">
                        {question.options.map((option, oIdx) => {
                          const isSelected = chosen === oIdx;
                          const isRightOption = oIdx === question.correctOptionIndex;

                          let styleClass =
                            'border-gray-200 dark:border-zinc-800 hover:bg-gray-50 dark:hover:bg-zinc-850';
                          if (quizSubmitted) {
                            if (isRightOption) {
                              styleClass =
                                'border-emerald-400 bg-emerald-50/70 dark:bg-emerald-950/30';
                            } else if (isSelected && !isRightOption) {
                              styleClass =
                                'border-red-400 bg-red-50/70 dark:bg-red-950/30';
                            }
                          } else if (isSelected) {
                            styleClass =
                              'border-violet-500 bg-violet-50/50 dark:bg-violet-950/20';
                          }

                          return (
                            <label
                              key={oIdx}
                              className={`flex items-center gap-3 border p-3 rounded-lg transition-colors ${
                                quizSubmitted ? 'cursor-default' : 'cursor-pointer'
                              } ${styleClass}`}
                            >
                              <input
                                type="radio"
                                name={`quiz-q-${qIdx}`}
                                checked={isSelected}
                                disabled={quizSubmitted}
                                onChange={() =>
                                  setSelectedAnswers((prev) => ({ ...prev, [qIdx]: oIdx }))
                                }
                                className="w-4 h-4 text-violet-600 shrink-0"
                              />
                              <span className="text-sm text-gray-700 dark:text-zinc-200 flex-1">
                                {option}
                              </span>
                              {quizSubmitted && isRightOption && (
                                <CheckCircle size={16} className="text-emerald-600 shrink-0" />
                              )}
                              {quizSubmitted && isSelected && !isRightOption && (
                                <XCircle size={16} className="text-red-500 shrink-0" />
                              )}
                            </label>
                          );
                        })}
                      </div>

                      {quizSubmitted && !isCorrect && (
                        <p className="text-xs text-red-600 dark:text-red-400">
                          Correct answer: {question.options[question.correctOptionIndex]}
                        </p>
                      )}
                    </div>
                  );
                })}

                {!quizSubmitted && (
                  <div className="flex justify-end pt-2 border-t border-gray-100 dark:border-zinc-800">
                    <button
                      type="button"
                      disabled={!allQuestionsAnswered}
                      onClick={handleSubmitQuiz}
                      className="px-4 py-2 bg-violet-600 hover:bg-violet-700 disabled:bg-violet-400 disabled:cursor-not-allowed text-white font-bold rounded-lg text-sm transition-all"
                    >
                      Submit Quiz
                    </button>
                  </div>
                )}
              </div>
            )}
          </div>
        );

      default:
        return null;
    }
  };

  return (
    <div className="space-y-4 w-full">
      {renderPlayer()}
      <h2 className="text-xl font-bold text-gray-900 dark:text-white mt-4">{lesson.title}</h2>
    </div>
  );
};

export default LessonVideo;
