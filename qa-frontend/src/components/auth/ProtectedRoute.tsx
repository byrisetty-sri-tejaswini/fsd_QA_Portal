import React, {useEffect} from "react";
import { Navigate } from "react-router-dom";
import { useAuth } from "../../hooks/redux";
import { useGetUserProfileQuery } from "../../services/api";

interface ProtectedRouteProps {
  children: React.ReactNode;
  roles?: string[]; 
}

const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, roles }) => {
  const { isAuthenticated, loading } = useAuth();
  const {
    data: userProfile,
    isLoading: profileLoading,
    error,
  } = useGetUserProfileQuery(undefined, {
    skip: !isAuthenticated, // Skip if not authenticated
  });

  // Combine loading states
  const isLoading = loading || profileLoading;

  useEffect(() => {
    if (userProfile && userProfile.role) {
      localStorage.setItem("userRole", userProfile.role); // Sync role with localStorage
    }
  }, [userProfile]);

  if (loading) {
    return <p className="text-center text-gray-600">Loading...</p>;
  }

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (roles && userProfile && !roles.includes(userProfile.role)) {
    return <Navigate to="/dashboard" replace />; // Redirect non-admins to dashboard
  }

  if (error) {
    return <div className="error">Error loading profile. Please try again or <a href="/login">login</a>.</div>;
  }

  return <>{children}</>;
};

export default ProtectedRoute;