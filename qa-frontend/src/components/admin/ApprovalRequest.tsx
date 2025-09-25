import React, { useEffect } from "react";
import { Link } from "react-router-dom";
import { useGetUsersForApprovalQuery, useApproveUserMutation } from "../../services/api";


const ApprovalRequests: React.FC = () => {
    const { data: usersForApproval = [], isLoading, error } = useGetUsersForApprovalQuery();
    const [approveUser] = useApproveUserMutation();
    const token = localStorage.getItem("token");

    useEffect(() => {
        if (!token) {
            window.location.href = "/login"; // Redirect if no token
        }
    }, [token]);

    const handleApproveUser = async (userId: number) => {
        try {
            console.log("Attempting to approve user:", userId);
            await approveUser(userId).unwrap();
            alert(`User ${userId} approved successfully!`);

        } catch (err: any) {
            console.error("Approval failed:", err);
            alert(`Failed to approve user: ${err.status === 405 ? "Method not allowed. Check server configuration." : err.message}`);
        }
    };

    if (isLoading) return <div className="loading">Loading...</div>;
    if (error) return <div className="error">Error: {"Error occured"}</div>;

    return (
        <div className="approval-requests-container">
            <div className="Navbar">
                <h1 className="title">Q&A Portal Admin Dashboard</h1>
                <div className="links">
                    <Link to="/questions"><h3 className="Questions">Questions</h3></Link>
                    <Link to="/dashboard"><h3 className="Dashboard">Dashboard</h3></Link>
                    <Link to="/profile"><h3 className="Profile">Profile</h3></Link>
                    <Link to="/logout"><h3 className="Logout">Logout</h3></Link>
                </div>
            </div>
            <div className="navigate">
                <Link to="/dashboard/users" className="nav-link">
                    List of Users
                </Link>
                <Link to="/dashboard/approval" className="nav-link">
                    Approval Requests
                </Link>
                <Link to="/dashboard/roleapproval" className="nav-link">
                    Role Approval Requests
                </Link>

            </div>
            <h2 className="section-title">Approval Requests</h2>
            {usersForApproval.length === 0 ? (
                <p className="no-data">No users awaiting approval.</p>
            ) : (
                <div className="user-grid">
                    {usersForApproval.map((user) => (
                        <div key={user.id} className="user-card">
                            <p className="user-id">UserID: {user.id}</p>
                            <p className="user-info">Username: {user.username}</p>
                            <p className="user-info">Email: {user.email}</p>
                            <p className="user-info">Role: {user.role}</p>
                            <button onClick={() => handleApproveUser(user.id)} className="approve-btn">
                                Approve
                            </button>
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
};

export default ApprovalRequests;