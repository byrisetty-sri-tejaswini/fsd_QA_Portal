import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useGetQuestionByIdQuery, useAddAnswerMutation, useUpdateAnswerMutation, useDeleteAnswerMutation, useEndConversationMutation, useGetUserProfileQuery } from '../../services/api';
import { useAuth } from '../../hooks/redux';
import { Link } from 'react-router-dom';
import { Answer } from '../../types';

const QuestionDetail: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [answerContent, setAnswerContent] = useState('');
  const [editingAnswerId, setEditingAnswerId] = useState<number | null>(null);
  const [editContent, setEditContent] = useState<{ content: string }>({ content: '' });

  const { data: question, isLoading, error, refetch } = useGetQuestionByIdQuery(Number(id));
  const [addAnswer] = useAddAnswerMutation();
  const [endConversation] = useEndConversationMutation();
  const [editAnswer] = useUpdateAnswerMutation();
  const [deleteAnswer] = useDeleteAnswerMutation();

  const { data: userProfile } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated,
  });


  const handleSubmitAnswer = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!answerContent.trim()) return;

    if (!isAuthenticated || !userProfile || userProfile.isApproved === false) {
      alert('You must be an approved user to post an answer. Contact an admin for approval.');
      return;
    }

    try {
      await addAnswer({
        content: answerContent,
        questionId: Number(id)
      }).unwrap();

      setAnswerContent('');
      refetch();
    } catch (error) {
      console.error('Failed to add answer:', error);
    }
  };

  const handleEndConversation = async () => {
    try {
      const result = await endConversation(Number(id)).unwrap();
      refetch();
    } catch (error: any) {
      console.error('Failed to end conversation:', error);
      alert(`Failed to end conversation: ${error.data?.message || 'Unknown error'}`);
    }
  };

  const handleEditAnswer = (answer: Answer) => {
    setEditingAnswerId(answer.id);
    setEditContent({ content: answer.content });
  };

  const handleSaveEditAnswer = async (answerId: number) => {
    if (!editContent.content.trim()) {
      alert("Content is required.");
      return;
    }

    try {
      await editAnswer({ id: answerId, content: editContent.content, userId: userProfile?.id, questionId: Number(id) }).unwrap();
      setEditingAnswerId(null);
      refetch();
    } catch (error: any) {
      console.error("Failed to edit answer:", error);
      alert("Failed to edit answer. Check console for details.");
    }
  };

  const handleDeleteAnswer = async (answerId: number) => {
    if (window.confirm("Are you sure you want to delete this answer?")) {
      try {
        await deleteAnswer(answerId).unwrap();
        refetch();
      } catch (error: any) {
        console.error("Failed to delete answer:", error);
        alert("Failed to delete answer");
      }
    }
  };

  if (isLoading) return <div className="loading">Loading question...</div>;
  if (error) return <div className="error">Error loading question</div>;
  if (!question) return <div>Question not found</div>;

  const isAdmin = userProfile?.role === 'Admin';
  const isQuestionOwner = userProfile?.id === question.userId;
  const canShowEndButton = isAdmin || isQuestionOwner;
  
  const canAskAnswer = isAdmin || (isAuthenticated && userProfile?.isApproved === true);
  console.log("User Profile:", userProfile, "isAdmin:", isAdmin);

  return (
    <div className="MainContainer">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
          <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
          {isAuthenticated && <Link to="/logout"><h3 className="Logout">Logout</h3></Link>}
        </div>
      </div>

      <div className="question-detail-container">
        <button onClick={() => navigate(-1)} className="back-button">
          ← Back to Questions
        </button>

        <div className="question-header">
          <h1>{question.title}</h1>
          <div className="question-meta">
            <span>By {question.username}</span>
            <span>•</span>
            <span>{new Date(question.createdAt).toLocaleDateString()}</span>
            {question.isEnded && <span className="conversation-ended">• Conversation Ended</span>}
          </div>
        </div>

        <div className="question-content">
          <p>{question.content}</p>
        </div>

        {canShowEndButton && !question.isEnded && (
          <div className="admin-actions">
            <button onClick={handleEndConversation} className="end-conversation-btn">
              End Conversation
            </button>
          </div>
        )}

        <div className="answers-section">
          <h2>Answers ({question.answers?.length || 0})</h2>

          {question.answers?.map((answer) => {
            const isAnswerOwner = isAuthenticated && userProfile?.id === answer.userId;
            const canEditAnswer = isAdmin || (isAuthenticated && isAnswerOwner);
            const canDeleteAnswer = isAdmin || (isAuthenticated && isAnswerOwner);

            return (
              <div key={answer.id} className="answer-card">
                {editingAnswerId === answer.id ? (
                  <div className="answer-edit-form">
                    <textarea
                      value={editContent.content}
                      onChange={(e) => setEditContent({ content: e.target.value })}
                      placeholder="Edit your answer here..."
                      rows={4}
                      className="edit-textarea"
                    />
                    <div className="edit-actions">
                      <button onClick={() => handleSaveEditAnswer(answer.id)} className="save-btn">
                        Save
                      </button>
                      <button onClick={() => setEditingAnswerId(null)} className="cancel-btn">
                        Cancel
                      </button>
                    </div>
                  </div>
                ) : (
                  <>
                    <div className="answer-content">
                      <p>{answer.content}</p>
                    </div>
                    <div className="answer-meta">
                      <span>By {answer.username}</span>
                      <span>•</span>
                      <span>{new Date(answer.createdAt).toLocaleDateString()}</span>
                    </div>

                    {!question.isEnded && (canEditAnswer || canDeleteAnswer) && (
                      <div className="answer-actions">
                        {canEditAnswer && (
                          <button
                            onClick={() => handleEditAnswer(answer)}
                            disabled={editingAnswerId === answer.id}
                            className="edit-btn"
                          >
                            {editingAnswerId === answer.id ? "Editing..." : "Edit"}
                          </button>
                        )}
                        {canDeleteAnswer && (
                          <button
                            onClick={() => handleDeleteAnswer(answer.id)}
                            disabled={editingAnswerId === answer.id}
                            className="delete-btn"
                          >
                            {editingAnswerId === answer.id ? "Deleting..." : "Delete"}
                          </button>
                        )}
                      </div>
                    )}
                  </>
                )}
              </div>
            );
          })}

          {(!question.answers || question.answers.length === 0) && (
            <p className="no-answers">No answers yet. Be the first to answer!</p>
          )}
        </div>
        {canAskAnswer && (
          <form onSubmit={handleSubmitAnswer} className="answer-form">
            <h3>Your Answer</h3>
            <textarea
              value={answerContent}
              onChange={(e) => setAnswerContent(e.target.value)}
              placeholder="Write your answer here..."
              rows={5}
              required
            />
            <button type="submit" className="submit-answer-btn">
              Post Answer
            </button>
          </form>
        )}
        {question.isEnded && (
          <div className="conversation-ended-message">
            <p>This conversation has been ended. No new answers can be added.</p>
          </div>
        )}

        {!userProfile && (
          <div className="login-prompt">
            <p>Please <Link to="/login">login</Link> to answer this question.</p>
          </div>
        )}
      </div>
    </div>
  );
};

export default QuestionDetail;