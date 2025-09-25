import { useDispatch, useSelector, TypedUseSelectorHook } from 'react-redux';
import type { RootState, AppDispatch } from '../store/store';

export const useAppDispatch = () => useDispatch<AppDispatch>();
export const useAppSelector: TypedUseSelectorHook<RootState> = useSelector;

// Custom auth hook
export const useAuth = () => {
  const auth = useAppSelector((state) => state.auth);
  return {
    isAuthenticated: auth.isAuthenticated,
    user: auth.user || undefined,
    token: auth.token,
    loading: auth.loading 
  };
};