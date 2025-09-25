import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import Login from './auth/Login';
import Register from './auth/Register';
import Dashboard from './dashboard/Dashboard';
import ProtectedRoute from './auth/ProtectedRoute';
import { useAuth } from '../hooks/redux';
import Questions from './question/Questions';
import Logout from './auth/Logout';
import QuestionDetail from './question/QuestionDetail';
import AddQuestion from './question/AddQuestion';
import AdminDashboard from './dashboard/AdminDashboard';
import UsersList from './admin/UsersList';
import ApprovalRequests from './admin/ApprovalRequest';
import RoleApprovalRequests from './admin/RoleApprovalRequest';

const AppRouter: React.FC = () => {
  const { isAuthenticated, loading } = useAuth();

  // Show loading spinner while checking authentication
  if (loading) {
    return <p> Loading...</p>;
  }

  return (
    <Routes>
      {/* Public Routes */}
      <Route
        path="/register"
        element={
          isAuthenticated ? <Navigate to="/questions" replace /> : <Register />
        }
      />

      <Route
        path="/login"
        element={
          isAuthenticated ? <Navigate to="/dashboard" replace /> : <Login />
        }
      />

      {/* Protected Routes */}
      <Route
        path="/dashboard"
        element={
          <ProtectedRoute>
            <Dashboard />
          </ProtectedRoute>
        }
      />

      <Route
        path="/admin"
        element={
          <ProtectedRoute roles={["Admin"]}>
            <AdminDashboard />
          </ProtectedRoute>
        }
      />
      <Route
        path="/dashboard"
        element={
          <AdminDashboard />
        }
      />
      <Route
        path="/dashboard/users"
        element={
          <UsersList />
        }
      />
      <Route
        path="/dashboard/approval"
        element={
          <ApprovalRequests />
        }
      />

      <Route 
      path="/dashboard/roleapproval"
      element={
        <RoleApprovalRequests/>
      }
      />

      

      {/* Questions Route - Public (accessible without login) */}
      <Route
        path="/questions"
        element={<Questions />}
      />

      <Route
        path="/questions/:id"
        element={
          <ProtectedRoute>
            <QuestionDetail />
          </ProtectedRoute>
        }
      />

      <Route
        path="/questions/add"
        element={
          <ProtectedRoute>
            <AddQuestion />
          </ProtectedRoute>
        }
      />

      <Route
        path='/logout'
        element={<Logout />}
      />

      {/* Default redirect - Show questions page first instead of login */}
      <Route
        path="/"
        element={
          <Navigate to="/questions" replace />
        }
      />

      {/* Catch all route - redirect to questions page */}
      <Route
        path="*"
        element={
          <Navigate to="/questions" replace />
        }
      />
    </Routes>
  );
};

export default AppRouter;