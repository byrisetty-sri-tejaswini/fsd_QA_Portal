import React, { useEffect } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useApproveUserMutation, useGetUserProfileQuery, useApproveAdminRequestMutation, useGetUserQuestionsQuery, useGetUserAnswersQuery } from "../../services/api";
import { useAuth } from "../../hooks/redux";

interface UserDTO {
  id: number;
  username: string;
  email: string;
  role: string;
}

const AdminDashboard: React.FC = () => {
  const [approveUser] = useApproveUserMutation();
  const [approveAdminRequest] = useApproveAdminRequestMutation();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const token = localStorage.getItem("token");
  const { data: userProfile, isLoading, error } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated, // Skip if not authenticated
  });

  const {
    data: userQuestions,
    isLoading: questionsLoading,
    error: questionsError
  } = useGetUserQuestionsQuery(userProfile?.id!, {
    skip: !isAuthenticated || !userProfile?.id,
  });

  const {
    data: userAnswers,
    isLoading: answersLoading,
    error: answersError
  } = useGetUserAnswersQuery(userProfile?.id!, {
    skip: !isAuthenticated || !userProfile?.id,
  });

  useEffect(() => {
    if (!token) {
      navigate("/login");
    }
  }, [navigate, token]);


  if (isLoading) return <div className="loading">Loading...</div>;
  // if (error) return <div className="error">Error: {error.message}</div>;

  return (
    <div className="admin-dashboard">
      <div className="Navbar">
        <h1 className="title">Q&A Portal Admin Dashboard</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
          <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
        </div>
      </div>
      <div className="navigate">
        <Link to="/dashboard/users" className="nav-link">
          List of Users
        </Link>
        <Link to="/dashboard/approval" className="nav-link">
          Post Approval Requests
        </Link>
        <Link to="/dashboard/roleapproval" className="nav-link">
          Role Approval Requests
        </Link>

      </div>

      <div className="dashboard-content">
        <h2>Welcome to the Dashboard, {userProfile?.username}!</h2>

        {/* User Profile Section */}
        <div className="user-profile-section">
          <h3>Your Profile</h3>
          <div className="profile-details">
            <p><strong>ID:</strong> {userProfile?.id}</p>
            <p><strong>Username:</strong> {userProfile?.username}</p>
            <p><strong>Email:</strong> {userProfile?.email}</p>
            <p><strong>Role:</strong> {userProfile?.role}</p>
            <p><strong>Account Created:</strong> {userProfile?.createdAt ? new Date(userProfile.createdAt).toLocaleDateString() : "N/A"}</p>
          </div>
        </div>
      </div>
      {/* My Questions Section*/}
      <div className="user-questions-section">
        <h3>My Questions</h3>
        {questionsLoading ? (
          <p>Loading your questions...</p>
        ) : questionsError ? (
          <p className="error">Error loading questions: {(questionsError as any).data?.message || 'Unknown error'}</p>
        ) : userQuestions && userQuestions.length > 0 ? (
          <div className="questions-list">
            {userQuestions.map((question: any) => (
              <div key={question.id} className="question-item">
                <h4>{question.title}</h4>
                <p>{question.content}</p>
                <p><small>Posted on: {new Date(question.createdAt).toLocaleDateString()}</small></p>
                {/* Optional: Link to question details */}
                <Link to={`/questions/${question.id}`}>View Details</Link>
              </div>
            ))}
          </div>
        ) : (
          <p>No questions posted yet. <Link to="/questions/add">Create one now!</Link></p>
        )}
      </div>

      {/* New: My Answers Section */}
      <div className="user-answers-section">
        <h3>My Answers</h3>
        {answersLoading ? (
          <p>Loading your answers...</p>
        ) : answersError ? (
          <p className="error">Error loading answers: {(answersError as any).data?.message || 'Unknown error'}</p>
        ) : userAnswers && userAnswers.length > 0 ? (
          <div className="answers-list">
            {userAnswers.map((answer: any) => (
              <div key={answer.id} className="answer-item">
                <p>{answer.content}</p>
                <p><small>Answered on: {new Date(answer.createdAt).toLocaleDateString()}</small></p>
                {/* Optional: Show related question title */}
                {answer.questionTitle && <p><strong>Question:</strong> {answer.questionTitle}</p>}
                {/* Optional: Link to question details */}
                <Link to={`/questions/${answer.questionId}`}>View Question</Link>
              </div>
            ))}
          </div>
        ) : (
          <p>No answers posted yet. Start answering questions!</p>
        )}
      </div>
    </div>
  );
};

export default AdminDashboard;