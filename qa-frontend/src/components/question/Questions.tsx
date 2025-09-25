import React, { useState } from "react";
import { Link } from "react-router-dom";
import { useGetQuestionsQuery, useUpdateQuestionMutation, useDeleteQuestionMutation, useGetUserProfileQuery } from "../../services/api";
import { useAuth } from "../../hooks/redux";
import { Question } from "../../types";

const Questions: React.FC = () => {
  const { data: questions, isLoading, error, refetch } = useGetQuestionsQuery();
  const [deleteQuestion] = useDeleteQuestionMutation();
  const [editQuestion] = useUpdateQuestionMutation();
  const { isAuthenticated } = useAuth();
  const [deletingId, setDeletingId] = useState<number | null>(null);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [editContent, setEditContent] = useState<{ title: string; content: string }>({ title: "", content: "" });

  const { data: userProfile } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated,
  });


  const handleEdit = (id: number, question: Question) => {
    setEditingId(id);
    setEditContent({ title: question.title, content: question.content });
  };

  const handleSaveEdit = async (id: number) => {
    if (!editContent.title.trim() || !editContent.content.trim()) {
      alert("Title and content are required.");
      return;
    }

    try {
      await editQuestion({ id, title: editContent.title, content: editContent.content }).unwrap();
      setEditingId(null);
      refetch();
    } catch (error: any) {
      console.error("Failed to edit question:", error);
      alert("Failed to edit question. Check console for details.");
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm("Are you sure you want to delete this question?")) {
      setDeletingId(id);
      try {
        await deleteQuestion(id).unwrap();
        refetch();
      } catch (error: any) {
        console.error("Failed to delete question:", error);
        alert("Failed to delete question");
      } finally {
        setDeletingId(null);
      }
    }
  };

  if (isLoading) return <div>Loading questions...</div>;
  if (error) return <div>Error loading questions</div>;

  const isAdmin = userProfile?.role === "Admin";
  const canAskQuestion = isAdmin || (isAuthenticated && userProfile?.isApproved === true);
  console.log("User Profile:", userProfile, "isAdmin:", isAdmin);
  console.log("UserProfile:", userProfile, "isAdmin:", isAdmin);

  return (
    <div className="MainContainer">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
          {isAuthenticated && <Link to="/logout"><h3 className="Logout">Logout</h3></Link>}
        </div>
      </div>

      <div className="questions-content">
        <h1>All Questions</h1>
        {userProfile && (
          <div className="welcome-message">
            Welcome, <strong>{userProfile.username}</strong>!
            {isAdmin && <span className="admin-badge">ADMIN</span>}
          </div>
        )}
        <div className="questions-grid">
          {questions?.map((question: Question) => {
            const isOwner = isAuthenticated && userProfile?.id === question.userId;
            const canEdit = isAdmin || (isAuthenticated && isOwner);
            const canDelete = isAdmin || (isAuthenticated && isOwner);
            return (
              <div key={question.id} className="question-card-container">
                {editingId === question.id ? (
                  <div className="question-edit-form">
                    <input
                      type="text"
                      value={editContent.title}
                      onChange={(e) => setEditContent({ ...editContent, title: e.target.value })}
                      placeholder="Enter new title"
                      className="edit-input"
                    />
                    <textarea
                      value={editContent.content}
                      onChange={(e) => setEditContent({ ...editContent, content: e.target.value })}
                      placeholder="Enter new content"
                      className="edit-textarea"
                      rows={4}
                    />
                    <div className="edit-actions">
                      <button onClick={() => handleSaveEdit(question.id)} className="save-btn">
                        Save
                      </button>
                      <button onClick={() => setEditingId(null)} className="cancel-btn">
                        Cancel
                      </button>
                    </div>
                  </div>
                ) : (
                  <div className="question-card-wrapper">
                    <Link to={`/questions/${question.id}`} className="question-link">
                      <div className="question-card">
                        <h3>{question.title}</h3>
                        <p className="question-preview">{question.content.substring(0, 150)}...</p>
                        <div className="question-meta">
                          <span>By {question.username}</span>
                          <span> • </span>
                          <span>{new Date(question.createdAt).toLocaleDateString()}</span>
                          {question.isEnded && <span className="conversation-ended-badge">Ended</span>}
                        </div>
                      </div>
                    </Link>
                    {!question.isEnded && (canEdit || canDelete) && (
                      <div className="question-actions">
                        {canEdit && (
                          <button
                            onClick={() => handleEdit(question.id, question)}
                            disabled={editingId === question.id}
                            className="edit-btn"
                          >
                            {editingId === question.id ? "Editing..." : "Edit"}
                          </button>
                        )}
                        {canDelete && (
                          <button
                            onClick={() => handleDelete(question.id)}
                            disabled={deletingId === question.id}
                            className="delete-btn"
                          >
                            {deletingId === question.id ? "Deleting..." : "Delete"}
                          </button>
                        )}
                      </div>
                    )}
                  </div>
                )}
              </div>
            );
          })}
        </div>

        {questions && questions.length === 0 ? (
          <div className="no-questions">
            <p>No questions yet. Be the first to ask!</p>
            {isAuthenticated && userProfile?.isApproved===true && (
              <Link to="/questions/add" className="ask-first-btn">
                Ask Your Question
              </Link>
            )}
          </div>
        ) : (
          canAskQuestion && (
            <div className="add-question-container">
              <Link to="/questions/add" className="ask-question-btn">
                Ask a Question
              </Link>
            </div>
          )
        )}
      </div>
    </div>
  );
};

export default Questions;