import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAddQuestionMutation, useGetUserProfileQuery } from '../../services/api';
import { useAuth } from '../../hooks/redux';
import { Link } from 'react-router-dom';

interface UserDTO {
  id: number;
  username: string;
  email: string;
  role: string;
  isApproved?: boolean; 
}

const AddQuestion: React.FC = () => {
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const { data: userProfile } = useGetUserProfileQuery(undefined, { skip: !isAuthenticated });
  const [addQuestion, { isLoading }] = useAddQuestionMutation();

  const [formData, setFormData] = useState({
    title: '',
    content: ''
  });
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');

    if (!formData.title.trim() || !formData.content.trim()) {
      setError('Please fill in all fields');
      return;
    }
console.log(userProfile?.isApproved);

    if (!isAuthenticated || !userProfile || userProfile.isApproved === false || userProfile.isApproved === undefined) {
      setError('You must be an approved user to post a question. Contact an admin for approval.');
      return;
    }

    try {
      await addQuestion({
        title: formData.title,
        content: formData.content
      }).unwrap();
      
      setSuccess(true);
      setFormData({ title: '', content: '' });
      
      setTimeout(() => {
        navigate('/questions');
      }, 2000);
    } catch (error: any) {
      setError(error.data?.message || 'Failed to add question');
    }
  };

  if (!isAuthenticated) {
    return (
      <div className="MainContainer">
        <div className="Navbar">
          <h1 className="Title">Q&A Portal</h1>
          <div className="links">
            <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
            <Link to="/login"><h3 className="Login">Login</h3></Link>
            <Link to="/register"><h3 className="Register">Register</h3></Link>
          </div>
        </div>
        <div className="auth-required">
          <h2>Authentication Required</h2>
          <p>Please <Link to="/login">login</Link> to ask a question.</p>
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
          <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
          <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
          <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
        </div>
      </div>

      <div className="add-question-container">
        <div className="add-question-header">
          <h1>Ask a Question</h1>
          <p>Share your knowledge and get help from the community</p>
        </div>

        <form onSubmit={handleSubmit} className="add-question-form">
          {error && <div className="error-message">{error}</div>}
          {success && (
            <div className="success-message">
              Question added successfully! Redirecting to questions page...
            </div>
          )}

          <div className="form-group">
            <label htmlFor="title">Question Title *</label>
            <input
              type="text"
              id="title"
              name="title"
              value={formData.title}
              onChange={handleChange}
              placeholder="Enter a clear and descriptive title"
              required
              maxLength={200}
            />
            <span className="character-count">{formData.title.length}/200</span>
          </div>

          <div className="form-group">
            <label htmlFor="content">Question Details *</label>
            <textarea
              id="content"
              name="content"
              value={formData.content}
              onChange={handleChange}
              placeholder="Provide detailed information about your question. Include any relevant code, error messages, or context."
              rows={8}
              required
            />
          </div>

          <div className="form-actions">
            <button
              type="button"
              onClick={() => navigate('/questions')}
              className="cancel-btn"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={isLoading}
              className="submit-btn"
            >
              {isLoading ? 'Posting Question...' : 'Post Question'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AddQuestion;