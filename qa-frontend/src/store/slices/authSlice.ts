import { createSlice, PayloadAction } from '@reduxjs/toolkit'
import { UserDTO } from '../../types'

interface AuthState {
  user: UserDTO | null
  token: string | null
  isAuthenticated: boolean
  loading : boolean
}

const initialState: AuthState = {
  user: null,
  token: localStorage.getItem('token'),
  isAuthenticated: !!localStorage.getItem('token'),
  loading : false,
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setCredentials: (state, action: PayloadAction<{ user: UserDTO; token: string }>) => {
      state.user = action.payload.user
      state.token = action.payload.token
      state.isAuthenticated = true
      state.loading = false
      localStorage.setItem('token', action.payload.token)
    },

    setToken: (state, action: PayloadAction<{ token: string; role?: string }>) => { 
      state.token = action.payload.token
      state.isAuthenticated = true
      state.loading = false
      localStorage.setItem('token', action.payload.token)
      if (action.payload.role) {
        localStorage.setItem('role', action.payload.role)
      }
    },

    logout: (state) => {
      state.user = null
      state.token = null
      state.isAuthenticated = false
      localStorage.removeItem('token')
    },
  },
})

export const { setCredentials, setToken, logout } = authSlice.actions
export default authSlice.reducer;