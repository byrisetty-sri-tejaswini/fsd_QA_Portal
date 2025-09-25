import React, { useEffect } from "react";
import { Link, useNavigate } from "react-router-dom";
import { logout } from "../../store/slices/authSlice";
import { useAppDispatch } from "../../hooks/redux";
import {
  useGetUserProfileQuery, useSendPostRequestMutation, useRequestAdminApprovalMutation,
  useGetUserQuestionsQuery, useGetUserAnswersQuery
} from "../../services/api";
import { useAuth } from "../../hooks/redux";

const Dashboard = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [requestAdminApproval] = useRequestAdminApprovalMutation();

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

  const [sendPostRequest, { isLoading: requestLoading }] = useSendPostRequestMutation();

  const handleRequestPostApproval = async () => {
    try {
      await sendPostRequest().unwrap();
      alert('Request sent successfully. Await admin approval.');
    } catch (err: any) {
      alert(`Failed to send request: ${err.data?.message || 'Unknown error'}`);
    }
  };

  const handleRequest = async () => {
    try {
      await requestAdminApproval().unwrap();
      alert("Admin approval request sent successfully!");
    } catch (err: any) {
      alert("Failed to send request: " + err.message);
    }
  };

  const handleLogout = () => {
    dispatch(logout());
    localStorage.removeItem("token"); // Clear token from localStorage
    navigate("/login");
  };

  useEffect(() => {
    if (userProfile && userProfile.role === "Admin") {
      navigate("/admin"); // Redirect admins to admin dashboard
    }
  }, [userProfile, navigate]);

  if (isLoading) {
    return (
      <div className="MainContainer">
        <div className="Navbar">
          <h1 className="Title">Q&A Portal</h1>
          <div className="links">
            <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
            <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
            <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
          </div>
        </div>
        <div className="dashboard-content">
          <h2>Loading Dashboard...</h2>
        </div>
      </div>
    );
  }

  if (error || !userProfile) {
    return (
      <div className="MainContainer">
        <div className="Navbar">
          <h1 className="Title">Q&A Portal</h1>
          <div className="links">
            <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
            <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
            <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
          </div>
        </div>
        <div className="dashboard-content">
          <h2>Error loading dashboard. Please try again or <Link to="/login">login</Link>.</h2>
        </div>
      </div>
    );
  }

  return (
    <div className="MainContainer">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/logout" onClick={handleLogout}><h3 className="Logout">Logout</h3></Link>
        </div>
      </div>

      <div className="dashboard-content">
        <h2>Welcome to the Dashboard, {userProfile.username}!</h2>

        {/* User Profile Section */}
        <div className="user-profile-section">
          <h3>Your Profile</h3>
          <div className="profile-details">
            <p><strong>ID:</strong> {userProfile.id}</p>
            <p><strong>Username:</strong> {userProfile.username}</p>
            <p><strong>Email:</strong> {userProfile.email}</p>
            <p><strong>Role:</strong> {userProfile.role}</p>
            <p><strong>Account Created:</strong> {new Date(userProfile.createdAt).toLocaleDateString()}</p>
            <p>Can Post: {userProfile?.isApproved ? 'Yes' : 'No'}</p>
            {!userProfile?.isApproved && (
              <button onClick={handleRequestPostApproval} disabled={requestLoading}>
                {requestLoading ? 'Sending...' : 'Request Post Approval'}
              </button>
            )}
            <div>
              <h4>Request Admin Role</h4>
              <button onClick={handleRequest} disabled={isLoading}>
                {isLoading ? "Sending..." : "Request Admin Approval"}
              </button>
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
    </div>
  );
};

export default Dashboard;