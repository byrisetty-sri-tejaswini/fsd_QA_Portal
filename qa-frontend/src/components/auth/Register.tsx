import { useState } from "react"
import { UserCreateDTO } from "../../types"
import { useRegisterMutation, useLoginMutation } from "../../services/api"
import { Link, useNavigate } from "react-router-dom"


const Register = () => {
    const [formData, setFormData] = useState<UserCreateDTO>({
        username: '',
        email: '',
        password: '',
        role:''
    });
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    const [success, setSuccess] = useState(false);
    const [register] = useRegisterMutation();
    const [login] = useLoginMutation();
    const navigate = useNavigate();


    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value
        });
    };

    const handleSubmit = async (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setLoading(true);
        setError('');

        try {
            console.log(formData);
            await register(formData).unwrap();
            console.log("success");
            try {
                const loginResponse = await login({
                    username: formData.username,
                    password: formData.password
                }).unwrap();
                
                // Store token and user data in localStorage
                localStorage.setItem("token", loginResponse.token);
                setSuccess(true);
                
                navigate('/dashboard');
            }
            catch (logginError) {
                setError('Registration successful! Please login manually.');
            }
        }
        catch (e: any) {
            setError(e.response?.data?.message || 'Registration failed. Please try again.');
        }
        finally {
            setLoading(false);
        }
    };

    return (
        <div className="MainContainer">
            <div className="Navbar">
                <h1 className="Title">Q&A Portal</h1>
                <div className="links">
                    <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
                    <Link to="/register"><h3 className="Register">Register</h3></Link>
                    <Link to="/login"><h3 className="Login">Login</h3></Link>
                </div>
            </div>

            <div className="FormContainer">
                <form onSubmit={handleSubmit}>
                    <h1>Register</h1>
                    <label htmlFor="username">Username</label>
                    <input type="text"
                        name="username"
                        placeholder="Username"
                        value={formData.username}
                        onChange={handleChange}
                        required />

                    <label htmlFor="email">Email</label>
                    <input type="email"
                        name="email"
                        placeholder="Email"
                        value={formData.email}
                        onChange={handleChange}
                        required />

                    <label htmlFor="password">Password</label>
                    <div className="pw">
                        <input type="password"
                            name="password"
                            placeholder="Password"
                            value={formData.password}
                            onChange={handleChange}
                            required />
                    </div>
                    
                    <div className="haveacc">
                        <p> Already have an account?{' '}<Link to="/login"> Login </Link></p>
                    </div>
                    <button type="submit" disabled={loading}>Register</button>
                    {success && <p className="success">Registration successful! You can now log in.</p>}
                </form>
            </div>
        </div>
    );
};

export default Register;