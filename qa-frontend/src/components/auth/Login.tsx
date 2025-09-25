import { useState } from "react";
import { UserLoginDTO } from "../../types";
import { useLoginMutation } from "../../services/api";
import { Link } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setToken } from "../../store/slices/authSlice";

const Login = () => {
  const [formData, setFormData] = useState<UserLoginDTO>({
    username: "",
    password: "",
  });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(false);
  const [login] = useLoginMutation();
  const dispatch = useDispatch();

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    if (loading) return;
    setLoading(true);
    setError("");
    setSuccess(false);

    try {
      const response = await login(formData).unwrap();

      dispatch(setToken({token: response.token, role:response.role}));
      setTimeout(() => setError("Login successfull! Redirecting..."), 100);

    } 
    catch (error: any) 
    {
      if (error.status === 401) {
        setError("Incorrect username or password. Please try again.");
      } else if (error.data?.message) {
        setError(error.data.message);
      } else {
        setError("Login failed. Please check your credentials and try again.");
      }
    }
    finally {
      setLoading(false);
    }

  };

  return (
    <div className="Login-container">
      <div className="Navbar">
        <h1 className="Title">Q&A Portal</h1>
        <div className="links">
          <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
          <Link to="/register"><h3 className="Register">Register</h3></Link>
        </div>
      </div>
      <form onSubmit={handleSubmit}>
        <h1>Login</h1>
        <div>
          <label htmlFor="username">Username</label>
          <input
            type="text"
            id="username"
            name="username"
            required
            value={formData.username}
            onChange={handleChange}
            placeholder="Enter your Username"
          />
          <label htmlFor="password">Password</label>
          <input
            type="password"
            id="password"
            name="password"
            required
            value={formData.password}
            onChange={handleChange}
            placeholder="Enter your Password"
          />
        </div>
        <button type="submit" disabled={loading}>
          {loading ? "Signing in..." : "Sign in"}
        </button>
        <div>
          <p>
            Don't have an account?{" "}
            <Link to="/register">Sign Up</Link>
          </p>
        </div>
        {error && <p className="error">{error}</p>}
        {success && <p className="success">Login successful!</p>}
      </form>
    </div>
  );
};

export default Login;