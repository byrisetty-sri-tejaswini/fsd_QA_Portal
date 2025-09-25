import React, { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAppDispatch } from '../../hooks/redux';
import { logout } from '../../store/slices/authSlice';

const Logout: React.FC = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  useEffect(() => {
    dispatch(logout());
    
    const timer = setTimeout(() => {
      navigate('/login');
    }, 1000);

    return () => clearTimeout(timer);
  }, [dispatch, navigate]);

  return (
    <div className="logout-container">
      <h2>Logging out...</h2>
      <p>You are being redirected to the login page.</p>
    </div>
  );
};

export default Logout;